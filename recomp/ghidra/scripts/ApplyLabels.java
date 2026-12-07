// Applies a "va,name,kind" CSV (func = label+disassemble+function, data = label only).
// Usage: -preScript/-postScript ApplyLabels.java <labels.csv>

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.List;

public class ApplyLabels extends GhidraScript {
    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 1) {
            printerr("ERROR: usage: ApplyLabels.java <labels.csv>");
            return;
        }
        List<String> rows = Files.readAllLines(Paths.get(args[0]));
        int labels = 0;
        int functions = 0;
        int failures = 0;
        for (String row : rows) {
            if (row.isBlank()) {
                continue;
            }
            String[] fields = row.split(",", -1);
            if (fields.length != 3) {
                printerr("ERROR: malformed row: " + row);
                failures++;
                continue;
            }
            String name = fields[1].trim();
            String kind = fields[2].trim();
            try {
                Address addr = toAddr(Long.parseLong(fields[0].trim().replace("0x", ""), 16));
                if (!name.isEmpty()) {
                    createLabel(addr, name, true);
                    labels++;
                }
                if (kind.equals("data")) {
                    continue;
                }
                // an earlier mis-disassembly of padding can straddle the entry and block disassemble()
                Instruction straddling = getInstructionContaining(addr);
                if (straddling != null && !straddling.getMinAddress().equals(addr)) {
                    clearListing(straddling.getMinAddress(), straddling.getMaxAddress());
                }
                if (getInstructionAt(addr) == null) {
                    disassemble(addr);
                }
                if (getFunctionAt(addr) == null) {
                    if (createFunction(addr, name.isEmpty() ? null : name) != null) {
                        functions++;
                    } else {
                        Function covering = getFunctionContaining(addr);
                        printerr("WARN: no function created at " + addr
                                + (covering == null ? "" : ", inside " + covering.getName()));
                    }
                }
            } catch (Exception e) {
                printerr("ERROR: " + row + ": " + e.getMessage());
                failures++;
            }
        }
        println("ApplyLabels: applied " + labels + " labels, created " + functions
                + " functions, " + failures + " failures");
    }
}
