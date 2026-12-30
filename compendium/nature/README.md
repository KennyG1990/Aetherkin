# How the families live

One page for each family: the company it keeps, its year, what it hunts, what it quarrels about, how its young play.

**Most of this isn't in the game yet** (`in_game: no`). These pages are the lore to build from. They aren't part of the in-game handbook, which only tells what creatures do now. What gets built, and in which order, is on the board (AK-SPEC-34).

The block at the top of each page is the same in short, for programs:

| Key | Meaning |
| --- | --- |
| `company` | `alone`, `pair` or `group` for the grown ones, `group` with how many |
| `hunts`, `hunted_by` | by species. Animals of the base game have their plain names |
| `rivals` | who it quarrels with, `own kind` for its own |
| `gives_way`, `mobs`, `friends` | whom it avoids, whom it drives off together, whom it likes to be near |
| `quarrel_season`, `quarrel_over` | when, and about what |
| `summer`, `winter` | where it is then |
| `play` | games of the young |

Creatures have no sexes in the game, so the pages speak of grown ones and young ones.

`python tools/check_nature.py` checks that the pages agree with each other and with what each species eats.
