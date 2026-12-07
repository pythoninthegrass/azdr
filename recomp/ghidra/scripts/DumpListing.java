// Prints the disassembly of the functions containing the given addresses: a bare hex VA
// for resident code, or "<overlay_block_name>::<hex va>" for overlay code (see
// ghidra/scripts/ImportOverlays.java).
// Usage: -postScript DumpListing.java <va>[,<va>...]

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;

public class DumpListing extends GhidraScript {
    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 1) {
            printerr("ERROR: usage: DumpListing.java <va>[,<va>...]");
            return;
        }
        for (String va : args[0].split(",")) {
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
            println("LISTING ; function " + fn.getName() + " @ " + fn.getEntryPoint());
            for (Instruction ins : currentProgram.getListing().getInstructions(fn.getBody(), true)) {
                println("LISTING " + ins.getAddress() + "  " + ins);
            }
        }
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
