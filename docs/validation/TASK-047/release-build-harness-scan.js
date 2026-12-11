const fs=require('fs'),zlib=require('zlib'),path=require('path');
const terms=['enter_interior','own_goods','town_progress','hold_item','HarnessBridge','IHarnessGame','azdrHarness','DevHarness','HarnessKeyDriver','TowerCommands','azdrHarnessReady'];
for (const dir of process.argv.slice(2)) {
  console.log('==',dir);
  for (const f of fs.readdirSync(path.join(dir,'Build'))) {
    let b=fs.readFileSync(path.join(dir,'Build',f));
    if (f.endsWith('.br')) b=zlib.brotliDecompressSync(b);
    const s=b.toString('latin1');
    console.log(f, b.length, terms.filter(t=>s.includes(t)).join(',')||'(none)');
  }
}
