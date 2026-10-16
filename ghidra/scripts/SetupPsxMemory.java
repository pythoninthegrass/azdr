// Fills in the RAM/scratchpad map and recovers $gp (header's gp0 is 0 here).
// Usage: -preScript SetupPsxMemory.java <t_addr hex> <t_size hex> <entry hex>

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.lang.Register;
import ghidra.program.model.listing.ProgramContext;
import ghidra.program.model.mem.Memory;
import ghidra.program.model.mem.MemoryBlock;
import java.math.BigInteger;

public class SetupPsxMemory extends GhidraScript {
    private static final long RAM_BASE = 0x80000000L;
    private static final long RAM_SIZE = 0x00200000L;
    private static final long SCRATCHPAD_BASE = 0x1F800000L;
    private static final long SCRATCHPAD_SIZE = 0x400L;
    private static final long GP_SCAN_WINDOW = 0x400L;

    @Override
    protected void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 3) {
            printerr("ERROR: usage: SetupPsxMemory.java <t_addr hex> <t_size hex> <entry hex>");
            return;
        }
        long tAddr = Long.parseLong(args[0], 16);
        long tSize = Long.parseLong(args[1], 16);
        long entry = Long.parseLong(args[2], 16);

        relabelExeBlock();
        addRamFiller(tAddr, tSize);
        addScratchpad();

        Long gp = findGp(toAddr(entry), toAddr(entry + GP_SCAN_WINDOW));
        if (gp == null) {
            printerr("ERROR: SetupPsxMemory: no lui $gp / addiu|ori $gp pair found within "
                    + GP_SCAN_WINDOW + " bytes of entry " + toAddr(entry));
            return;
        }
        setGp(gp);
        println("SetupPsxMemory: exe block renamed, RAM filler + scratchpad added, gp=0x"
                + Long.toHexString(gp));
    }

    private void relabelExeBlock() throws Exception {
        MemoryBlock[] blocks = currentProgram.getMemory().getBlocks();
        if (blocks.length != 1) {
            printerr("WARN: expected exactly one block at import, found " + blocks.length);
        }
        MemoryBlock exe = blocks[0];
        exe.setName("exe");
        exe.setRead(true);
        exe.setWrite(true);
        exe.setExecute(true);
    }

    // Fills the 2 MB RAM window around the EXE's own [t_addr, t_addr+t_size) range.
    private void addRamFiller(long tAddr, long tSize) throws Exception {
        Memory mem = currentProgram.getMemory();
        long lowSize = tAddr - RAM_BASE;
        if (lowSize > 0) {
            MemoryBlock low = mem.createUninitializedBlock("ram_low", toAddr(RAM_BASE), lowSize, false);
            low.setRead(true);
            low.setWrite(true);
        }
        long highStart = tAddr + tSize;
        long highSize = (RAM_BASE + RAM_SIZE) - highStart;
        if (highSize > 0) {
            MemoryBlock high = mem.createUninitializedBlock("ram_high", toAddr(highStart), highSize, false);
            high.setRead(true);
            high.setWrite(true);
        }
    }

    private void addScratchpad() throws Exception {
        currentProgram.getMemory().createUninitializedBlock(
                "scratchpad", toAddr(SCRATCHPAD_BASE), SCRATCHPAD_SIZE, false);
    }

    // Matches lui $gp,hi + addiu|ori $gp,$gp,lo ($gp is register 28).
    private Long findGp(Address start, Address end) throws Exception {
        for (Address a = start; a.compareTo(end) < 0; a = a.add(4)) {
            int w1 = getInt(a);
            if (((w1 >>> 16) & 0xFFFF) != 0x3C1C) { // lui $gp, imm
                continue;
            }
            int hi = w1 & 0xFFFF;
            Address next = a.add(4);
            int w2 = getInt(next);
            int top2 = (w2 >>> 16) & 0xFFFF;
            if (top2 == 0x279C) { // addiu $gp,$gp,imm (sign-extended)
                short lo = (short) (w2 & 0xFFFF);
                return ((long) hi << 16) + lo;
            }
            if (top2 == 0x379C) { // ori $gp,$gp,imm (zero-extended)
                long lo = w2 & 0xFFFFL;
                return ((long) hi << 16) | lo;
            }
        }
        return null;
    }

    private void setGp(long value) throws Exception {
        ProgramContext ctx = currentProgram.getProgramContext();
        Register gpReg = ctx.getRegister("gp");
        if (gpReg == null) {
            printerr("ERROR: SetupPsxMemory: no 'gp' register in this language");
            return;
        }
        ctx.setValue(gpReg, currentProgram.getMinAddress(), currentProgram.getMaxAddress(),
                BigInteger.valueOf(value));
    }
}
