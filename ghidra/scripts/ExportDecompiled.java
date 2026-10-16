// Decompiles functions (all, or just those containing the given VAs) to <outdir>/*.c + index.tsv.
// Usage: -postScript ExportDecompiled.java <outdir> [<va>[,<va>...]]

import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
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
                Function fn = getFunctionContaining(toAddr(Long.parseLong(va.trim().replace("0x", ""), 16)));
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
            String va = String.format("%08x", fn.getEntryPoint().getOffset());
            String name = fn.getName().replaceAll("[^A-Za-z0-9_.]", "_");
            String file = va + "_" + name + ".c";
            DecompileResults res = decomp.decompileFunction(fn, TIMEOUT_SECONDS, monitor);
            if (!res.decompileCompleted() || res.getDecompiledFunction() == null) {
                printerr("ERROR: decompile failed at 0x" + va + " " + fn.getName() + ": " + res.getErrorMessage());
                failures++;
                continue;
            }
            String body = "// 0x" + va + " " + fn.getName() + "\n" + res.getDecompiledFunction().getC();
            Files.writeString(out.resolve(file), body);
            index.add(va + "\t" + name + "\t" + file);
        }
        Files.write(out.resolve("index.tsv"), index);
        println("ExportDecompiled: wrote " + index.size() + " functions, " + failures + " failures");
    }
}
