#!/bin/bash
set -e
W=/Users/lance/git/azdr.TASK-046
S=/Users/lance/git/azdr.TASK-046/Assets/AzureDreams/Scripts
D=/private/tmp/claude-501/s/056244719106/scratchpad
cd $W && git checkout -- Assets
cd $D
RUN="$HOME/.local/bin/mise exec -- uv run --quiet --with tree-sitter --with tree-sitter-c-sharp python"
$RUN rewrite.py $S --apply --flatten-t $(cat flatten_list.txt) | rg '^(files changed|short|named|tuple|t_fl|en_acc)'
$RUN triple.py $S TowerGameController.Prologue.cs TowerGameController.JordaPrologue.cs
$RUN meals.py $S
python3 handedits.py $S
