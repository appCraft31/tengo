Le mode Puzzle dispose d’un socle solide, mais **la mesure des essais est incomplète et les étoiles distinguent peu les performances** :

- Les analytics identifient le mode, jamais le niveau.
- « Rejouer » produit une nouvelle fin sans nouveau `level_start`.
- Aucun des 20 niveaux ne permet d’obtenir une seule étoile après une victoire.
- **13 niveaux donnent systématiquement trois étoiles lorsqu’ils sont résolus.**

Analyse réalisée en lecture seule : lecture du code et calculs en mémoire, sans modification ni lancement d’Unity. Je n’ai pas trouvé de GDD dans les emplacements locaux examinés ; les constats ci-dessous reposent sur l’implémentation.

## 1. État des lieux du mode Puzzle

### 1.1. Description d’un niveau

Sources principales : [puzzles.json](../../unity/Assets/Resources/Puzzles/puzzles.json), [PuzzleLevel.cs](../../unity/Assets/Scripts/Core/Puzzles/PuzzleLevel.cs) et [PuzzleCatalog.cs](../../unity/Assets/Scripts/Core/Puzzles/PuzzleCatalog.cs).

Exemple réel :

```json
{
  "world": 1,
  "index": 1,
  "layout": "|73|5|72|393|1|",
  "moves": 4,
  "twoStarScore": 30,
  "threeStarScore": 50
}
```

| Champ | Fonction actuelle |
|---|---|
| `world`, `index` | Identifient le niveau dans le catalogue et la progression. |
| `layout` | Colonnes séparées par `|`, chiffres écrits **de bas en haut**. Un segment vide représente une colonne vide. |
| `moves` | Nombre de chaînes nécessaires à une résolution : somme initiale divisée par 10. |
| `twoStarScore` | Score minimal pour deux étoiles. |
| `threeStarScore` | Score minimal pour trois étoiles. |

`PuzzleCatalog.FromJson()` charge les données et le constructeur trie les niveaux par monde puis index.

`PuzzleLevel.MakeGrid()` appelle `GridModel.FromPuzzleLayout()`. La grille logique reste toujours de **7 colonnes × 9 lignes** ; les niveaux actuels n’en occupent qu’une partie.

**Limites du format actuel :**

- Aucun champ pour placer précisément pierres, ancrages, gel ou fleurs.
- Aucun objectif autre que vider la grille.
- Aucun paramètre de restriction de tracé, d’aide autorisée ou de déblocage de monde.
- Le lecteur de layout ignore les caractères hors `1–9` et les positions dépassant la grille ; il ne constitue donc pas une validation éditoriale stricte.
- `moves` n’est pas utilisé comme compteur limitant la partie.

### 1.2. Déroulement et fin de partie

Sources : [GridModel.cs](../../unity/Assets/Scripts/Core/Grid/GridModel.cs), [GameController.Input.cs](../../unity/Assets/Scripts/Game/GameController.Input.cs), [GameController.Path.cs](../../unity/Assets/Scripts/Game/GameController.Path.cs) et [GameController.End.cs](../../unity/Assets/Scripts/Game/GameController.End.cs).

Le joueur relie des bulles adjacentes, **diagonales comprises**, sans reprendre une bulle déjà présente dans le chemin. Il peut revenir en arrière pendant le geste.

- `TryAppendCell()` refuse une bulle faisant dépasser 10.
- `PointerUp()` valide uniquement une somme exactement égale à 10.
- `CommitPath()` crédite le score, retire les bulles et dégèle les voisines concernées.
- `AfterPop()` vérifie la victoire, puis applique la gravité.
- `AfterGravity()` déclenche la défaite si aucun coup valide ne subsiste.

**Victoire :** plus aucune bulle, via `IsGridEmpty()`. Les pierres ne comptent pas comme des bulles.

**Défaite :** il reste des bulles, mais `HasValidMove()` est faux.

**Sortie volontaire :** retour à la sélection des niveaux. Elle ne passe pas par l’enregistrement d’une fin de partie.

Il n’y a actuellement ni chronomètre ni remplissage de nouvelles bulles en Puzzle. Le plateau initial est fixe et la gravité agit verticalement, sans rapprochement horizontal des colonnes.

La progression en cours n’est pas sauvegardée pour reprendre un puzzle : `AppPaused()` et `GoBackToMenu()` réservent cette sauvegarde au mode normal.

### 1.3. Score et étoiles

[Scoring.ForPath()](../../unity/Assets/Scripts/Core/Grid/Scoring.cs) récompense fortement les chaînes longues :

| Bulles dans la chaîne | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Points | 10 | 30 | 100 | 200 | 350 | 550 | 800 | 1 100 | 1 450 |

`TriggerWin()` supprime explicitement le bonus de victoire de 1 000 points en Puzzle.

`PuzzleLevel.Stars(score)` attribue trois étoiles au-dessus du troisième seuil, deux au-dessus du deuxième, sinon une. Cette méthode ne vérifie pas la victoire : c’est `GameEndCoordinator.OnGameEnded()` qui ne l’appelle pour la progression que lorsque la grille a été vidée.

**Conséquence de conception :** tant que chaque coup enlève exactement 10 et qu’aucune autre mutation ne change les valeurs, le nombre de coups d’une résolution est fixe. Un objectif « finir en moins de coups » ne différencierait donc pas les solutions actuelles.

### 1.4. Progression, déblocage et récompenses

Sources : [PuzzleProgressRepository.cs](../../unity/Assets/Scripts/Core/Progression/PuzzleProgressRepository.cs), [PuzzleLevelsScreen.cs](../../unity/Assets/Scripts/Screens/PuzzleLevelsScreen.cs), [GameEndCoordinator.cs](../../unity/Assets/Scripts/Core/Game/GameEndCoordinator.cs) et [LevelCurve.cs](../../unity/Assets/Scripts/Core/Progression/LevelCurve.cs).

**Existant :**

- Le premier niveau d’un monde est toujours déverrouillé.
- `IsUnlocked(world, index)` exige au moins une étoile au niveau précédent du même monde.
- `Record()` conserve uniquement le meilleur nombre d’étoiles.
- La sélection affiche niveaux, étoiles, progression du monde et bouton vers le premier niveau accessible non résolu.
- Après une victoire, le panneau propose le niveau suivant **du même monde**.
- Les niveaux terminés restent rejouables.

**Récompenses directes :**

- Victoire : **40 XP**.
- Défaite enregistrée : **10 XP**.
- Pas de pièces directement attribuées par la branche Puzzle du coordinateur.
- Pas de bonus supplémentaire par étoile ni de récompense de fin de monde.
- Les relectures peuvent à nouveau attribuer l’XP : cette branche ne limite pas la récompense à la première résolution.

Les chaînes et fins de partie participent aussi aux missions, statistiques et succès généraux. Le Puzzle peut alimenter le miroir cognitif et planter ou renforcer une graine via `OfferSeed()`.

Attention à une distinction : le commentaire de `XpPuzzleAttempt` parle de puzzle « abandonné », mais **un retour volontaire avant la fin n’appelle pas ce crédit d’XP**.

**Pour plusieurs mondes :** le catalogue et le dépôt de progression sont déjà paramétrés par monde, mais l’accès depuis le menu ouvre actuellement le monde 1. Il manque un parcours de sélection et une politique de déblocage entre mondes.

### 1.5. Mécaniques déjà réutilisables

| Mécanique existante | Comportement réel | Disponibilité en Puzzle aujourd’hui |
|---|---|---|
| Gravité | Compacte les colonnes vers le bas. | Active. |
| Pierres — `Blocked` | Cases sans bulle ; interrompent les passages et segmentent la gravité. | Moteur prêt, absentes du catalogue. |
| Ancrages — `IsAnchored` | Bulles sélectionnables mais immobiles ; segmentent la gravité jusqu’à leur retrait. | Moteur prêt, absents du catalogue. |
| Gel — `IsFrozen` | Bulle inutilisable jusqu’à validation d’un chemin voisin, diagonales comprises. Une bulle gelée peut tomber. | Moteur prêt, absent du catalogue. |
| Fleurs — `Bloom` | Multiplient le score du chemin ; plusieurs fleurs utilisent le multiplicateur maximal, sans multiplication entre elles. | Moteur prêt, aucune fleur définie par les niveaux. |
| Indice | `PathSolver.ShowcasePath()` cherche une longue chaîne immédiate, par défaut de longueur maximale 5. | Interface réservée au mode normal. |
| Mélange | Réattribue les valeurs en conservant positions et propriétés. Garantit surtout un coup immédiat. | Réservé au mode normal. |
| Marteau | Retire une bulle indépendamment de la règle de somme. | Réservé au mode normal. |
| Seconde chance et indice vidéo | Aides du mode normal. | Absents en Puzzle. |

Les restrictions viennent notamment de `SetupBoosters()`, `PrepareSecondChance()` et `PlantBloomedFlowerIfAny()` dans [GameController.Boosters.cs](../../unity/Assets/Scripts/Game/GameController.Boosters.cs).

Le défi du jour utilise déjà trois twists, définis dans [DailyTwist.cs](../../unity/Assets/Scripts/Core/Daily/DailyTwist.cs) et [DailyTwists.cs](../../unity/Assets/Scripts/Core/Daily/DailyTwists.cs) :

- 9 pierres ;
- 6 bulles ancrées ;
- 6 bulles gelées.

[DailyChallenge.Make()](../../unity/Assets/Scripts/Core/Daily/DailyChallenge.cs) fait tourner ces twists et sélectionne des grilles déterministes parmi plusieurs candidates. Les difficultés cibles sont 30, 55 et 78 sur 100.

**Réutilisation recommandée :** reprendre ces comportements avec des placements éditoriaux explicites. Appliquer aléatoirement `PlaceObstacles()` à une grille de Puzzle existante retirerait des valeurs et pourrait détruire sa résolubilité.

### 1.6. Courbe des 20 niveaux

J’ai effectué une recherche exhaustive indépendante en mémoire, reproduisant les chemins de somme 10 et la gravité des grilles actuelles. Toutes les recherches ont terminé : les 20 niveaux ont au moins une solution.

Les scores ci-dessous sont les **minimum et maximum atteignables en vidant entièrement la grille**, avec le barème actuel. Cela ne signifie pas que tous les scores intermédiaires sont possibles. Ces calculs ne remplacent pas une validation dans le moteur C#.

| Niveau | Bulles | Colonnes occupées × hauteur maximale | Coups fixes | Seuils 2 / 3 étoiles | Score gagnant min–max |
|---|---:|---:|---:|---:|---:|
| 1 | 9 | 5 × 3 | 4 | 30 / 50 | 60 |
| 2 | 10 | 5 × 3 | 4 | 40 / 60 | 80 |
| 3 | 11 | 5 × 3 | 5 | 40 / 50 | 70 |
| 4 | 12 | 4 × 3 | 5 | 50 / 70 | 90 |
| 5 | 13 | 5 × 3 | 6 | 40 / 60 | 80 |
| 6 | 13 | 4 × 4 | 5 | 90 / 130 | 160 |
| 7 | 14 | 4 × 4 | 5 | 120 / 170 | 130–260 |
| 8 | 15 | 6 × 4 | 6 | 70 / 100 | 120 |
| 9 | 16 | 5 × 4 | 6 | 140 / 200 | 140–240 |
| 10 | 17 | 6 × 4 | 8 | 60 / 80 | 100 |
| 11 | 18 | 5 × 4 | 7 | 150 / 210 | 200–250 |
| 12 | 19 | 5 × 4 | 7 | 160 / 220 | 170–300 |
| 13 | 18 | 5 × 5 | 8 | 100 / 140 | 120–170 |
| 14 | 19 | 5 × 5 | 7 | 160 / 220 | 220–300 |
| 15 | 19 | 6 × 5 | 8 | 110 / 160 | 190 |
| 16 | 20 | 6 × 5 | 8 | 120 / 170 | 160–210 |
| 17 | 20 | 6 × 5 | 9 | 70 / 110 | 130 |
| 18 | 21 | 6 × 5 | 9 | 120 / 170 | 200 |
| 19 | 21 | 5 × 5 | 8 | 180 / 260 | 180–360 |
| 20 | 22 | 6 × 5 | 8 | 180 / 250 | 250–300 |

**Constats sur la difficulté :**

1. **La quantité de matière augmente**, de 9 à 22 bulles, mais les coups oscillent entre 4 et 9. Ce n’est pas une progression régulière.
2. **La difficulté dépend surtout des choix qui préservent une résolution.** Un grand nombre de coups disponibles peut masquer beaucoup d’impasses.
3. **Les seuils sont mal alignés avec les scores réellement possibles :**
   - aucune victoire à une étoile ;
   - trois étoiles automatiques aux niveaux **1–6, 8, 10, 14, 15, 17, 18 et 20** ;
   - distinction deux/trois étoiles uniquement aux niveaux **7, 9, 11, 12, 13, 16 et 19** ;
   - **11 niveaux ont un score gagnant unique** : changer leurs seuils ne peut pas créer trois performances distinctes.

Pour illustrer les ruptures, une politique artificielle choisissant uniformément un groupe valide distinct à chaque coup termine :

| Niveau | Probabilité synthétique de vider la grille |
|---|---:|
| 3 | 56,13 % |
| 4 | 2,78 % |
| 5 | 32,52 % |
| 11 | environ 0,03 % |
| 14 | environ 0,07 % |
| 19 | 9,93 % |
| 20 | 0,66 % |

**Ce ne sont pas des taux de réussite humains.** C’est un indicateur de fragilité des choix, qui justifie de mesurer particulièrement les niveaux 4, 11 et 14.

Enfin, [PuzzleProgressTests.CatalogInvariants()](../../unity/Assets/Tests/EditMode/PuzzleProgressTests.cs) vérifie somme, seuils et existence d’un premier coup ; il ne vérifie ni la résolution complète des 20 niveaux ni la pertinence des trois paliers d’étoiles.

## 2. Mesure et plan de marquage

### 2.1. Événements envoyés aujourd’hui

La chaîne d’envoi est :

`GameEndCoordinator` / contrôleur → `EventAnalytics` → `AnalyticsCatalog` → `FirebaseAnalyticsService.Send()`.

Sources : [AnalyticsCatalog.cs](../../unity/Assets/Scripts/Core/Analytics/AnalyticsCatalog.cs), [EventAnalytics.cs](../../unity/Assets/Scripts/Services/EventAnalytics.cs) et [FirebaseAnalyticsService.cs](../../unity/Assets/Scripts/Services/Native/FirebaseAnalyticsService.cs).

| Événement actuel | Paramètres | Déclenchement en Puzzle |
|---|---|---|
| `level_start` | `level_name="puzzle"` | `OnGameStarted()`, lors de la création d’une nouvelle partie hors reprise. |
| `level_end` | `level_name="puzzle"`, `success` entier, `score` | Fin gagnée ou bloquée via `OnGameEnded()`. |
| `first_game_start` | `mode`, `seconds_since_first_open` | Si c’est la première partie mesurée de l’installation. |
| `first_game_complete` | `mode`, `score`, `success`, délai depuis installation | Première fin mesurée, tous modes confondus. |
| `first_chain_complete` | `mode`, `length`, délai depuis installation | Première chaîne mesurée de l’installation. |
| `second_game_start` | `mode`, délai depuis installation | Première partie lancée après la première fin mesurée. |
| `mirror_insight_shown` | `kind` | Si un enseignement du miroir est produit. Sans contexte de niveau. |
| `seed_planted` | `power`, `strengthened` | Si une graine est plantée ou renforcée. Sans contexte de niveau. |

**Anomalie de comptage :** `GameController.PerformReset()` remet le puzzle à zéro sans appeler `OnGameStarted()`. La tentative rejouée peut ensuite envoyer `level_end`. Le ratio actuel fins/débuts est donc impropre à mesurer les essais.

**Absences :**

- ouverture du mode et affichage de sa sélection ;
- monde, niveau, version du contenu ;
- identifiant et numéro de tentative ;
- étoiles obtenues ;
- durée et progression au moment de sortir ;
- sortie volontaire ou redémarrage en cours ;
- première résolution d’un niveau ;
- retour spécifique au Puzzle les jours suivants.

Aucun `screen_view` explicite des écrans Unity concernés n’a été trouvé. Un éventuel suivi automatique natif ne suffit pas à identifier cette sélection interne.

Les événements `booster_used` existent, mais **aucun usage n’est normalement attendu en Puzzle puisque les boosters y sont désactivés**.

### 2.2. Ce que l’on peut mesurer actuellement

| Question | Réponse possible aujourd’hui |
|---|---|
| Combien ouvrent le mode ? | Non. Un début de partie exclut ceux qui consultent seulement la sélection. |
| À quel niveau abandonnent-ils ? | Non : aucun identifiant de niveau. |
| Réussite par niveau ? | Non. |
| Nombre d’essais ? | Non, et les relances ne renvoient pas de début. |
| Étoiles ? | Non envoyées. |
| Temps passé par niveau ? | Non. |
| Indices/boosters par niveau ? | Fonctionnalité absente ; contexte absent des événements génériques. |
| Retour au Puzzle à J+1/J+7 ? | Pas de mesure dédiée fiable dans les rapports actuels. |

Avec zéro dimension personnalisée, les paramètres collectés ne deviennent pas automatiquement des axes d’analyse utilisables. Il faut enregistrer les dimensions nécessaires ; Google précise aussi un délai usuel de 24–48 heures avant leur disponibilité. [Documentation GA4](https://support.google.com/analytics/answer/14239696?hl=fr).

Un export BigQuery déjà actif pourrait contenir les paramètres historiques bruts, mais il ne pourrait pas reconstruire les identifiants de niveau qui n’ont jamais été envoyés. [Schéma d’export](https://support.google.com/analytics/answer/7029846?hl=en).

### 2.3. Proposition : définir une tentative distincte de la progression

Une tentative commence lorsqu’une grille neuve devient jouable. Elle se termine par :

- `win` : objectif atteint ;
- `blocked` : aucun coup possible ;
- `abandon` : sortie explicite ou redémarrage avant la fin.

Une pause d’application suspend la tentative ; elle n’en crée pas une nouvelle.

**Point d’architecture important :** clôturer une tentative pour les analytics ne doit pas appeler artificiellement `GameEndCoordinator.OnGameEnded()`, qui attribue des récompenses et modifie la progression.

Conserver les événements génériques `level_start` et `level_end`, enrichis du contexte suivant :

```text
game_mode       = "puzzle"
puzzle_level_id = "w01_l04"
world_id        = "w01"
level_index     = "l04"
content_version = "puzzle_v2"
attempt_id      = identifiant unique
attempt_number  = entier
is_replay       = "yes" ou "no"
```

`attempt_number` augmente à chaque vraie tentative, y compris « Rejouer » et redémarrage, par installation/niveau/version. `is_replay` indique si le niveau était déjà résolu avant ce départ.

**Pour les dimensions d’application, envoyer des catégories textuelles.** La documentation GA4 signale que les valeurs entières ne sont pas analysées comme dimensions personnalisées d’événement dans les applications : employer `w01`, `l04`, `s3`, `yes/no`, et conserver des paramètres numériques distincts pour les métriques. [Documentation GA4](https://support.google.com/analytics/answer/14239696?hl=fr).

### 2.4. Événements proposés

Les paramètres supplémentaires ci-dessous s’ajoutent au contexte d’une tentative lorsque celui-ci existe.

| Événement | Quand l’envoyer | Paramètres spécifiques |
|---|---|---|
| `puzzle_open` | Entrée depuis le menu/autre mode, ou retour au premier plan avec le Puzzle actif. Une fois par visite. | `entry_point`, `world_id`, `content_version` |
| `puzzle_first_open` | Première ouverture observée depuis l’installation du marquage. Une seule fois. | Même contexte d’entrée |
| `puzzle_map_view` | Affichage effectif de la sélection, y compris retour d’une partie. | `world_id`, `entry_point`, `completed_levels`, `stars_total`, `frontier_level` |
| `level_start` | Grille neuve prête, **y compris après `PerformReset()`**. | Conserver `level_name="puzzle"` ; ajouter `entry_point` et `attempt_bucket` |
| `level_end` | Une seule fois par tentative gagnée, bloquée ou explicitement quittée. | Voir détail ci-dessous |
| `puzzle_first_clear` | Première résolution du niveau, déterminée à partir de la progression antérieure. | `stars`, `stars_earned`, `time_to_first_clear_s` ; le contexte contient `attempt_number` |
| `booster_used` | Aide effectivement délivrée, si elle devient disponible en Puzzle. | Conserver `item_name` ; ajouter `booster_type`, `help_source` |
| `puzzle_checkpoint` | Mise en arrière-plan et toutes les 30 secondes de jeu au premier plan. | Durée cumulée, coups, bulles restantes et compteurs d’aides |

**Paramètres de `level_end` :**

| Paramètre | Type / valeurs |
|---|---|
| `level_name` | `"puzzle"` pour conserver le contrat existant |
| `success` | Entier existant : 1 pour victoire, sinon 0 |
| `score` | Entier |
| `result` | `"win"`, `"blocked"`, `"abandon"` |
| `exit_reason` | `"none"`, `"back"`, `"restart"` |
| `stars` | `"s0"` à `"s3"` |
| `stars_earned` | Entier 0 à 3 |
| `active_time_s` | Secondes cumulées au premier plan, réflexion comprise ; hors arrière-plan et panneau de résultat |
| `moves_used` | Nombre de chaînes validées |
| `bubbles_left` | Nombre de bulles restantes |
| `hints_used`, `shuffles_used`, `hammers_used` | Compteurs entiers |
| `assisted` | `"yes"` / `"no"` |
| `attempt_bucket` | `"first"`, `"a2_3"`, `"a4_9"`, `"a10_plus"` |

Cela représente **23 paramètres avec le contexte commun**, sous la limite de 25.

Règles de fiabilité :

- Une fin déjà envoyée ne doit pas être renvoyée lorsque le joueur quitte le panneau.
- Redémarrer une partie en cours clôture l’ancienne tentative, puis en ouvre une autre.
- Pause/reprise conserve `attempt_id`.
- Un arrêt brutal ne garantit aucun événement final : conserver le dernier état local et exploiter les checkpoints. Dans les analyses, distinguer tentative interrompue/inconnue et sortie explicitement observée.
- `puzzle_first_open` signifie « première ouverture observée par ce marquage », pas nécessairement première utilisation historique pour un joueur existant.

### 2.5. Dimensions et métriques GA4 à créer

Dans **Administration → Définitions personnalisées**, créer ces dimensions de portée **Événement** :

| Groupe | Paramètres à enregistrer |
|---|---|
| Identification | `game_mode`, `puzzle_level_id`, `world_id`, `level_index`, `content_version` |
| Parcours | `entry_point`, `attempt_bucket`, `is_replay` |
| Résultat | `result`, `stars`, `exit_reason` |
| Aides | `booster_type`, `help_source`, `assisted` |

Soit **14 dimensions**. Ajouter provisoirement `level_name` pour lire le marquage existant si cette dimension n’est pas disponible parmi les dimensions prédéfinies : **15 au total**.

Créer séparément une dimension utilisateur pour la propriété existante `build_channel`, afin de sélectionner la production.

**Ne pas enregistrer** `attempt_id` en dimension : sa cardinalité serait inutilement élevée. Le garder pour les rapprochements dans BigQuery.

Métriques personnalisées à prévoir, lorsqu’aucune métrique prédéfinie équivalente n’existe :

- `score`, `stars_earned` ;
- `active_time_s`, `time_to_first_clear_s` ;
- `moves_used`, `bubbles_left` ;
- `hints_used`, `shuffles_used`, `hammers_used` ;
- `attempt_number`, à exploiter notamment sur `puzzle_first_clear`.

Toujours filtrer les métriques cumulatives sur le bon événement : **additionner les durées des checkpoints et de la fin compterait plusieurs fois le même temps**.

Contraintes vérifiées :

- **50 dimensions personnalisées d’événement** pour une propriété standard ; les métriques disposent d’un quota séparé. [Limites de configuration](https://support.google.com/analytics/answer/12229528?hl=en).
- Noms d’événements et de paramètres : **40 caractères maximum**.
- **25 paramètres par événement**.
- Aucun événement distinct par niveau : utiliser des paramètres. [Limites de collecte](https://support.google.com/analytics/answer/9267744?hl=en).

Enregistrer les définitions avant la sortie du nouveau marquage, puis vérifier les séquences dans DebugView. Les nouvelles dimensions ne reconstruiront pas les informations absentes de l’historique.

### 2.6. Rapports et explorations à construire

| Rapport | Construction | Indicateurs |
|---|---|---|
| **Accès au Puzzle** | Entonnoir `puzzle_open` → `puzzle_map_view` → `level_start` → victoire | Utilisateurs distincts, passage de consultation à jeu |
| **Difficulté par niveau** | Exploration libre : lignes `puzzle_level_id`, colonnes événements/résultats | Départs, victoires, blocages, sorties, joueurs concernés |
| **Progression du monde** | Quatre entonnoirs de cinq niveaux : départ puis première résolution de chaque niveau | Décrochage entre niveaux et pendant un niveau |
| **Étoiles** | `level_end`, `result=win`, lignes niveau, colonnes `stars` | Répartition 1/2/3 ; premières victoires séparées des relectures |
| **Effort et aides** | Par niveau/version, durée, essais et aides | Temps moyen, tentatives avant première réussite, part assistée |
| **Retour au Puzzle** | Cohorte incluse par `puzzle_first_open`, retour par `puzzle_open` | Retour à J+1, J+3, J+7 |

GA4 limite un entonnoir à **10 étapes** : cinq niveaux avec départ et résolution remplissent cette limite. Employer des étapes indirectement suivies pour autoriser les événements intermédiaires. [Exploration d’entonnoir](https://support.google.com/analytics/answer/9327974).

Définir explicitement les dénominateurs :

- **Réussite par tentative** : tentatives gagnées / tentatives démarrées dans une cohorte suffisamment ancienne.
- **Réussite par joueur et niveau** : joueurs ayant résolu / joueurs ayant commencé.
- **Essais avant première victoire** : `attempt_number` sur `puzzle_first_clear`, avec analyse séparée des joueurs encore non résolus.
- **Décrochage à sept jours** : niveau commencé, sans résolution dans les sept jours suivants. Exclure les départs trop récents pour disposer de cette fenêtre.
- **Décrochage après victoire** : niveau résolu, mais niveau suivant non commencé dans la fenêtre retenue.

Pour les médianes, percentiles, rapprochements exacts par tentative et abandons différés, utiliser BigQuery. Les entonnoirs GA4 comptent des parcours utilisateurs et ne remplacent pas une table d’essais.

La cohorte doit mesurer un retour **au Puzzle**, pas simplement une nouvelle ouverture de l’application. [Exploration des cohortes](https://support.google.com/analytics/answer/9670133?hl=en).

## 3. Nouveaux défis et production de niveaux

### 3.1. Quatorze types de défis proposés

Tout ce tableau relève de la **proposition**, même lorsqu’il réutilise un comportement existant.

Effort indicatif après mise en place d’un format enrichi et d’un moteur d’objectifs commun : **S : 0,5–2 jours ; M : 3–5 jours ; L : 1–2 semaines**, hors production complète d’un monde.

| Défi | Principe et intérêt pour le joueur | Réutilisation existante | Effort | Risque principal |
|---|---|---|---|---|
| **1. Le complément réservé** | Un `1` permet plusieurs chaînes, mais doit être conservé pour un `9` rendu accessible plus tard. Apprendre à anticiper la dernière paire. | Layout, gravité, règle actuelle ; aucun nouvel objet nécessaire. | S | Impasse ressentie comme arbitraire si introduite trop tôt. |
| **2. Les dominos de gravité** | Retirer un premier 10 pour rapprocher les éléments d’un deuxième, puis d’un troisième. Faire comprendre les conséquences du geste. | `ApplyGravity()`. | S | Cascade difficile à prévoir visuellement. |
| **3. Les fenêtres du labyrinthe** | Des pierres imposent des passages étroits ; certaines diagonales deviennent indispensables. Développer la lecture spatiale. | `Blocked`, adjacence à huit directions, gravité segmentée. | M | Une diagonale non prévue peut supprimer le défi. |
| **4. Le pont ancré** | Une bulle ancrée maintient une séparation utile ; la retirer au bon moment déclenche la chute recherchée. | `IsAnchored`, segments de gravité. | M | Confusion entre ancrage et bulle impossible à sélectionner. |
| **5. Le dégel en relais** | Former un 10 près d’une bulle gelée, puis utiliser celle-ci pour accéder à la zone suivante. Planifier plusieurs étapes. | `IsFrozen`, `ThawFrozenBubbles()`. | M | Gel initial sans amorce jouable. |
| **6. Le bouquet optimal** | Vider le plateau et utiliser une fleur dans une chaîne d’au moins quatre bulles. Choisir le bon moment pour consommer le multiplicateur. | `Bloom`, `BloomMultiplier()`, score. | M | Fleur utilisable trop facilement dans toutes les solutions. |
| **7. Le grand dix** | Réussir au moins une chaîne de longueur imposée, par exemple quatre ou cinq, puis vider la grille. Explorer les partitions de 10. | Longueur déjà connue dans `CommitPath()`. | M | Objectif incompatible avec les valeurs proposées. |
| **8. La cadence** | Respecter une suite affichée de longueurs, par exemple 2, puis 3, puis 4 bulles. Chercher plusieurs écritures du même total. | Longueur des chaînes, score, progression de coups. | M | Charge de mémoire ; afficher en permanence l’étape attendue. |
| **9. La récolte ciblée** | Retirer toutes les bulles marquées avant une échéance en chaînes ; les autres deviennent des ressources. Varier l’objectif de victoire. | Identité stable des bulles, retrait, gravité. | M | Ambiguïté entre objectif principal et étoiles bonus. |
| **10. L’invitée du dernier dix** | Une bulle spéciale doit appartenir à la dernière chaîne du plateau. Travailler à rebours. | Identité des bulles, fin de grille. | M | Échec tardif frustrant ; condition toujours visible. |
| **11. Les cases runiques** | Faire passer des chaînes de somme 10 sur plusieurs cases marquées, puis vider la grille. Les marques appartiennent aux cases. | Coordonnées des chemins et gravité. | M | Confusion entre marque attachée à la case et à la bulle. |
| **12. Pair, impair** | Chaque chaîne doit alterner valeurs paires et impaires tout en totalisant 10. Ajouter une contrainte locale lisible. | Parcours adjacent, valeurs, solveur à étendre. | M | Divergence entre validation tactile, indices et solveur. |
| **13. Les portes à clé** | Retirer une bulle-clé dans un 10 ouvre une case auparavant bloquée et change la gravité. Donner un objectif spatial intermédiaire. | Pierres et gravité ; ajout d’un lien clé/porte. | L | Nouveaux blocages et transitions difficiles à valider. |
| **14. Les jumelles basculantes** | Deux bulles liées échangent leurs valeurs, par exemple `6/4` puis `4/6`, après chaque chaîne tant qu’elles sont toutes deux présentes. Anticiper l’état suivant. | `WithValue()`, identité, copie de grille. | L | Lisibilité et augmentation de l’espace de recherche. |

Les jumelles conservent leur somme pendant l’échange ; cela évite de casser l’invariant global. Une simple bulle changeant arbitrairement de valeur demanderait une autre logique de validation.

**Choix recommandé pour commencer :** cascades, pierres, ancrages, gel et fleurs. Ils offrent déjà plusieurs familles de raisonnement avec peu de nouvelles règles fondamentales.

### 3.2. Structure proposée : cinq mondes de vingt niveaux

| Monde | Niveaux 1–5 | Niveaux 6–10 | Niveaux 11–15 | Niveaux 16–20 |
|---|---|---|---|---|
| **1 — Faire dix** | Compléments simples | Cascades de gravité | Chaînes longues et score | Choix à anticiper, synthèse |
| **2 — Architecte** | Pierres | Ponts ancrés | Pierres + ancrages | Cases runiques et synthèse |
| **3 — Dégel** | Gel très accessible | Relais de dégel | Bulles cibles | Gel + géométrie ; portes en extension |
| **4 — Jardin** | Fleurs | Bouquet optimal | Bulle du dernier dix | Combinaisons de maîtrise |
| **5 — Variations** | Cadences | Alternance pair/impair | Jumelles basculantes | Synthèses limitées à deux contraintes |

Principes d’introduction :

- Présenter chaque règle sur une petite grille où son effet est évident.
- Donner ensuite quelques niveaux d’application sans autre nouveauté.
- Insérer des niveaux de respiration après les pics.
- Réserver les combinaisons aux règles déjà comprises.
- Éviter qu’un niveau difficile bloque tout le contenu suivant : proposer, par exemple, une branche secondaire accessible avec une progression partielle.

Le catalogue reconnaît plusieurs mondes ; **la sélection des mondes, leurs conditions d’accès et le passage au monde suivant restent à développer**.

### 3.3. Faire évoluer les données

Proposition : conserver les identifiants existants, puis ajouter un format versionné contenant :

- valeurs et coordonnées explicites ;
- pierres ;
- propriétés des bulles : ancrée, gelée, fleur, marque spéciale ;
- objectif principal ;
- objectifs de maîtrise ;
- restrictions de tracé ;
- aides autorisées ;
- version du contenu.

Garder le lecteur historique pour les vingt niveaux actuels.

Pour les étoiles, deux approches cohérentes :

1. **Niveaux à scores variés :** paliers calculés sur les scores gagnants réellement atteignables.
2. **Niveaux à score fixe :** une étoile pour résoudre, puis objectifs secondaires explicites pour deux et trois étoiles.

Cette deuxième approche est nécessaire si l’on conserve les onze grilles dont le score gagnant est unique. Une hausse de seuils seule créerait des étoiles impossibles, sans nouveau défi.

### 3.4. Ce que les outils existants prouvent réellement

| Outil | Ce qu’il apporte | Limite actuelle |
|---|---|---|
| `HasValidMove()` / `IsSolvable()` | Existence d’un coup immédiat. | Ne prouve pas qu’on peut vider la grille. |
| `PathSolver.ShowcasePath()` | Une longue chaîne immédiate. | Ne garantit pas que ce choix préserve une solution complète. |
| `GridValidator.Assess()` | Parties aléatoires, groupes courts, paires, durée avant blocage, score médian. | Validateur de richesse du défi quotidien, pas preuve de résolution. |
| `BoardSolver.SolveToEmpty()` | Recherche d’une séquence vidant une petite grille. | Retourne une solution, pas les meilleures performances ni toutes les alternatives. |

Sources : [GridValidator.cs](../../unity/Assets/Scripts/Core/Grid/GridValidator.cs), [PathSolver.cs](../../unity/Assets/Scripts/Core/Grid/PathSolver.cs) et [BoardSolver.cs](../../unity/Assets/Scripts/Game/BoardSolver.cs).

Points à traiter avant industrialisation :

- `BoardSolver` utilise par défaut `maxLen=9`, alors qu’un chemin de dix `1` est légal.
- Un retour `null` peut signifier dépassement du budget de 200 000 nœuds, pas preuve d’impossibilité.
- Sa clé d’état ne représente pas les ancrages ni les fleurs ; elle doit être enrichie pour les nouveaux contenus.
- `GridValidator` simule seulement des chemins jusqu’à cinq bulles et ne multiplie pas le score par les fleurs.
- Sa difficulté est calibrée sur de grandes grilles quotidiennes. Les bornes de 10–17 coups simulés ne conviennent pas directement aux puzzles actuels de 4–9 coups.
- `SumTenGroups()` déduplique par ensemble de cases. Pour une contrainte dépendant de l’ordre du chemin, il faut préserver les ordres pertinents ou intégrer la contrainte pendant l’exploration.

### 3.5. Chaîne proposée pour produire beaucoup de niveaux

**1. Générer par recettes déterministes.**

Chaque recette fixe une famille de raisonnement, une forme, une quantité de matière et un budget de complexité. Générer autour d’une séquence souhaitée peut accélérer la production, mais chaque candidate doit ensuite être vérifiée.

**2. Filtrer rapidement.**

Contrôler :

- format, coordonnées et identifiants ;
- valeurs autorisées ;
- somme compatible avec l’objectif ;
- absence de bulle sur une pierre ;
- premier coup disponible ;
- présence effective des éléments nécessaires au défi.

**3. Prouver l’objectif avec un solveur complet.**

Étendre `BoardSolver` pour retourner :

- une solution rejouable servant de certificat ;
- statut distinct : résolu, impossible, budget dépassé ;
- scores gagnants minimal et maximal ;
- atteignabilité des objectifs secondaires ;
- nombre de choix gagnants aux étapes importantes.

La transition de jeu devrait être partagée entre simulation, solveur et jeu : retrait, dégel, changements d’état, gravité, objectifs.

**4. Classer la difficulté avec plusieurs critères.**

Ne pas utiliser seulement taille et nombre de coups :

| Critère | Ce qu’il mesure |
|---|---|
| Choix valides / choix menant à une solution | Quantité de pièges |
| Profondeur avant qu’un mauvais choix devienne bloquant | Anticipation nécessaire |
| Décisions non forcées | Complexité réelle du raisonnement |
| Longueur des chaînes nécessaires | Recherche de partitions et difficulté gestuelle |
| Dépendance à la gravité | Lecture spatiale |
| Écart entre score de résolution et score optimal | Difficulté de maîtrise |
| Résultats de politiques simples | Indicateur complémentaire, à calibrer sur les joueurs |

**5. Contrôle qualité automatique avant publication.**

- Rejouer le certificat jusqu’à l’objectif.
- Vérifier chaque palier d’étoiles : atteignable et réellement distinct.
- Vérifier qu’aucune aide promise ne suggère un coup condamnant le niveau.
- Tester gel, ancrages, fleurs et objectifs dans les états rencontrés.
- Détecter les doublons, notamment par symétrie horizontale ; une rotation ne préserve pas nécessairement la gravité.
- Produire un rapport par niveau : recette, version, difficulté estimée, preuves et avertissements.

**6. Validation humaine et calibration réelle.**

Faire jouer un échantillon de chaque recette sur téléphone, puis confronter les résultats aux essais, temps, abandons et aides mesurés. Conserver les meilleures étoiles historiques lors d’un rééquilibrage ; utiliser `content_version` pour séparer les performances avant/après.

## 4. Les cinq actions à faire d’abord

Estimations en jours de travail pour une personne connaissant le projet, recette comprise.

| Priorité | Action concrète | Effort estimé | Résultat attendu |
|---|---|---:|---|
| **1** | Instrumenter le cycle complet d’essai, corriger les relances, créer les dimensions GA4 et les premières explorations. | **2–4 jours** | Savoir quels niveaux bloquent, combien d’essais ils demandent et si les joueurs reviennent. |
| **2** | Ajouter l’audit de résolution et de scores au moteur C#, puis revoir étoiles et ordre des vingt niveaux. | **2–3 jours** | Étoiles cohérentes ; premiers pics de difficulté mieux placés. |
| **3** | Créer le format enrichi, un petit moteur d’objectifs et la navigation entre mondes. | **3–5 jours** | Pouvoir produire du contenu varié sans ajouter une branche spécifique par niveau. |
| **4** | Produire et valider un monde de vingt niveaux utilisant pierres et ancrages, avec une progression pédagogique. | **3–5 jours après le socle** | Doubler le contenu avec des mécaniques déjà présentes. |
| **5** | Ajouter un indice Puzzle fondé sur une solution complète, puis le mesurer par niveau. | **2–4 jours** | Réduire les blocages frustrants avec une aide fiable. |

Pour cette dernière action, commencer par **l’indice**. Le Mélange change la somme totale et le Marteau retire une valeur hors d’un groupe de 10 : leur activation telle quelle pourrait rendre un puzzle impossible à terminer. Ils nécessitent une conception spécifique au mode Puzzle.