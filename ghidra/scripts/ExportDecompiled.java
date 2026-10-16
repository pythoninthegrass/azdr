// Decompiles functions (all, or just those containing the given VAs) to <outdir>/*.c + index.tsv.
// A VA is a bare hex VA for resident code, or "<overlay_block_name>::<hex va>" for overlay
// code (see ghidra/scripts/ImportOverlays.java).
// Usage: -postScript ExportDecompiled.java <outdir> [<va>[,<va>...]]

import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionIterator;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Set;

public class ExportDecompiled extends GhidraScript {
    private static final int TIMEOUT_SECONDS = 60;

    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 1 && args.length != 2) {
            printerr("ERROR: usage: ExportDecompiled.java <outdir> [<va>[,<va>...]]");
            return;
        }
        Path out = Paths.get(args[0]);
        Files.createDirectories(out);

        List<Function> targets = new ArrayList<>();
        if (args.length == 2) {
            Set<Function> seen = new LinkedHashSet<>();
            for (String va : args[1].split(",")) {
                Address addr = parseVa(va.trim());
                if (addr == null) {
                    printerr("ERROR: unresolvable address: " + va);
                    continue;
                }
                Function fn = getFunctionContaining(addr);
                if (fn == null) {
                    printerr("ERROR: no function containing " + va);
                    continue;
                }
                if (seen.add(fn)) {
                    targets.add(fn);
                }
            }
        } else {
            FunctionIterator functions = currentProgram.getFunctionManager().getFunctions(true);
            for (Function fn : functions) {
                targets.add(fn);
            }
        }

        DecompInterface decomp = new DecompInterface();
        decomp.openProgram(currentProgram);
        List<String> index = new ArrayList<>();
        int failures = 0;
        for (Function fn : targets) {
            Address entry = fn.getEntryPoint();
            String vaHex = String.format("%08x", entry.getOffset());
            // Overlay functions can share an offset with resident code or another overlay,
            // so prefix the filename with the (unique) overlay space name to avoid collisions.
            String spacePrefix = entry.getAddressSpace().isOverlaySpace()
                    ? entry.getAddressSpace().getName() + "_" : "";
            String name = fn.getName().replaceAll("[^A-Za-z0-9_.]", "_");
            String file = spacePrefix + vaHex + "_" + name + ".c";
            DecompileResults res = decomp.decompileFunction(fn, TIMEOUT_SECONDS, monitor);
            if (!res.decompileCompleted() || res.getDecompiledFunction() == null) {
                printerr("ERROR: decompile failed at " + entry + " " + fn.getName() + ": " + res.getErrorMessage());
                failures++;
                continue;
            }
            String body = "// " + entry + " " + fn.getName() + "\n" + res.getDecompiledFunction().getC();
            Files.writeString(out.resolve(file), body);
            index.add(entry + "\t" + name + "\t" + file);
        }
        Files.write(out.resolve("index.tsv"), index);
        println("ExportDecompiled: wrote " + index.size() + " functions, " + failures + " failures");
    }

    // "ovl_80002000_0::800027b4" addresses an overlay space; a bare hex string addresses
    // the default (resident) space.
    private Address parseVa(String va) throws Exception {
        if (va.contains("::")) {
            return toAddr(va);
        }
        return toAddr(Long.parseLong(va.replace("0x", ""), 16));
    }
}
