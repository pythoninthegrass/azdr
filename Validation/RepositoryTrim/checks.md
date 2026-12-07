# Repository trim and release verification

- A fresh SSH clone from GitHub after the rewrite checked out `6087fee4` in 17.96 seconds. Its Git pack was 43.84 MiB, down from the original 1.69 GiB transfer.
- Restoring the bundle in a clean clone twice left the checkout clean. All 6,900 bundled files and 17,740 retained Unity and package files matched their original Git blob IDs.
- The restored checkout passed all 16 Python tests. Unity EditMode matched the baseline exactly: 250 passed, the same 13 failures, and 2 inconclusive. The Editor log had no C# compiler warnings or errors.
- The asset policy rejected a tracked texture and a 6 MiB file, even when a later commit removed both. The GitHub Asset policy and Release Please workflows passed after the rewrite.
- The six focused release asset tests passed after adding automatic publication. The tests cover a fresh upload, a matching attachment on retry, and rejection of missing or mismatched attachment checksums.
- [v0.1.0](https://github.com/pythoninthegrass/azure-dreams-reimagined/releases/tag/v0.1.0) is published with `unity-assets.zip` (965,361,364 bytes). GitHub reports SHA-256 `b852f5a35d08ff1d16bb6c7e8df0803aa858301d78e884865718325462edbf61`, which matches `unity-assets.lock.json`.

Visual checks do not apply to this change: the restored Unity files match the original bytes, and the workflow does not change gameplay or rendering.
