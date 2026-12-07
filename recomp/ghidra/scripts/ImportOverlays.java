// Loads overlay bodies decoded by scripts/ghidra_overlays.py as Ghidra overlay memory
// blocks (one block, one address space, per capture) and seeds functions in each.
// Each overlay gets its own address space so captures sharing a load_addr never
// clobber each other. Overlay code is addressed as "<block_name>::<hex va>" from
// re:disasm/re:decompile, not a bare hex VA.
// Usage: -preScript ImportOverlays.java <manifest.csv>

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSpace;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.mem.Memory;
import ghidra.program.model.mem.MemoryBlock;
import java.io.FileInputStream;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.List;

public class ImportOverlays extends GhidraScript {
    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 1) {
            printerr("ERROR: usage: ImportOverlays.java <manifest.csv>");
            return;
        }
        List<String> rows = Files.readAllLines(Paths.get(args[0]));
        int overlays = 0;
        int functions = 0;
        int failures = 0;
        for (String row : rows) {
            if (row.isBlank()) {
                continue;
            }
            String[] fields = row.split(",", -1);
            if (fields.length < 4) {
                printerr("ERROR: malformed row: " + row);
                failures++;
                continue;
            }
            String blockName = fields[0].trim();
            String binPath = fields[3].trim();
            String seedsField = fields.length >= 5 ? fields[4].trim() : "";
            try {
                long loadAddr = Long.parseLong(fields[1].trim().replace("0x", ""), 16);
                long size = Long.parseLong(fields[2].trim());
                MemoryBlock block = createOverlayBlock(blockName, loadAddr, size, binPath);
                AddressSpace ovlSpace = block.getStart().getAddressSpace();
                overlays++;
                if (!seedsField.isEmpty()) {
                    for (String seed : seedsField.split(";")) {
                        if (seedFunction(ovlSpace, seed.trim())) {
                            functions++;
                        } else {
                            failures++;
                        }
                    }
                }
            } catch (Exception e) {
                printerr("ERROR: " + row + ": " + e.getMessage());
                failures++;
            }
        }
        println("ImportOverlays: loaded " + overlays + " overlay blocks, seeded " + functions
                + " functions, " + failures + " failures");
    }

    private MemoryBlock createOverlayBlock(String blockName, long loadAddr, long size, String binPath)
            throws Exception {
        Memory mem = currentProgram.getMemory();
        Address start = toAddr(loadAddr);
        try (FileInputStream in = new FileInputStream(binPath)) {
            MemoryBlock block = mem.createInitializedBlock(blockName, start, in, size, monitor, true);
            block.setRead(true);
            block.setExecute(true);
            return block;
        }
    }

    private boolean seedFunction(AddressSpace ovlSpace, String seedHex) {
        try {
            long offset = Long.parseLong(seedHex.replace("0x", ""), 16);
            Address addr = ovlSpace.getAddress(offset);
            Instruction straddling = getInstructionContaining(addr);
            if (straddling != null && !straddling.getMinAddress().equals(addr)) {
                clearListing(straddling.getMinAddress(), straddling.getMaxAddress());
            }
            if (getInstructionAt(addr) == null) {
                disassemble(addr);
            }
            if (getFunctionAt(addr) == null && createFunction(addr, null) == null) {
                printerr("WARN: no function created at " + addr);
                return false;
            }
            return true;
        } catch (Exception e) {
            printerr("ERROR: seed " + seedHex + ": " + e.getMessage());
            return false;
        }
    }
}
