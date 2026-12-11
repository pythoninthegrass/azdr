# TASK-046.02 live check (story and dialogue text)

Build `Build/WebGL-dev-t015` (Web-Dev export of main after the TASK-046 merge), driven through azdr-mcp. No Editor Play mode; the owner PlayerPrefs plist hash is unchanged around the run. Recipes are the ones in `docs/development.md` (new_game, enter_interior, key, hold).

| Screen | Evidence |
| --- | --- |
| Restaurant: Patty's greeting and the eat choice, all English | `*-046-02-restaurant-patty.png` |
| General store: heroine gift offer ("[This is for you.]" / "[Well... Nothing.]") | `*-046-02-heroine-gift-offer.png` |
| Fur's gift reply, English | `*-046-02-heroine-gift-reply.png` |

These cover the StoryTalk and StoryAsk helpers that lost their Portuguese parameter. TASK-046.07 still owns the full sweep of every story scene.
