# Ten Go — plan marketing 30 jours (3 décembre 2026 → 2 janvier 2027)

Question directrice : comment obtenir plus de joueurs et de revenus avec Ten Go sans alourdir le jeu ni la maintenance ?

Convention : **[mesuré]** = donnée relevée le 3 décembre 2026 (App Store Connect, AdMob et Firebase via la plateforme
AppCraft, fiches publiques, code du dépôt) ; **[hypothèse]** = interprétation à confirmer. Les volumes sont très
faibles (13 à 15 téléchargements iOS par mois) : aucun pourcentage ci-dessous n'est statistiquement solide.

## 1. Diagnostic

### 1.1 Le problème n'est pas la visibilité brute, c'est le clic en recherche

Entonnoir App Store, 2 novembre – 1er décembre 2026 **[mesuré]** :

| Source | Apparitions | Visites de fiche | Téléchargements | Visites / apparitions |
|---|---|---|---|---|
| Recherche | 2 576 | 31 | 10 | **1,2 %** |
| Navigation | 255 | 15 | 2 | 5,9 % |
| Autre app | – | 4 | 3 | – |
| Total | 2 831 | 51 | 15 | 1,8 % (repère jeux du catalogue : 5,0 %) |

- Une fois sur la fiche, 25 % des visiteurs téléchargent (repère catalogue : 15 %). **La fiche convertit bien ;
  c'est la vignette de recherche (icône, nom, sous-titre, 3 premières captures) qui ne fait pas cliquer**, et les
  recherches sur lesquelles l'app sort sont peu qualifiées.
- Aucun mot recherché n'est dans le top 10. Meilleures positions utiles : ナンバーチェーン (nanbā chēn — « number
  chain ») 22e au Japon, « number chain » 26e et « make 10 » 98e aux États-Unis, « faire 10 » 18e en France
  (popularité 5). Les 12 « top 10 » relevés sont des expressions sans volume (« som rustig », « haz suma »…).
- Émirats arabes unis : 295 apparitions, 0 visite. Trafic de recherche non pertinent.
- Par pays (30 j, apparitions / téléchargements) : US 524/1, JP 252/1, FR 208/3, MX 153/3, GB 85/1.

### 1.2 La baisse de 60 % sur 90 jours vient surtout de la fin d'un trafic externe

Sur 90 jours : 216 visites de fiche contre **2 683** sur les 90 jours précédents (pour seulement 4 262
apparitions) **[mesuré]**. Des visites sans apparitions ne viennent pas de la recherche : c'est un trafic externe
qui s'est arrêté. **Ce n'est pas de la publicité** : aucune campagne n'a tourné sur le jeu ces derniers mois
(confirmé par Nicolas le 3 décembre ; les dossiers `marketing/tiktok` et `marketing/google-ads` n'ont pas donné lieu
à une diffusion). La source est mesurée : sur 180 jours, « App referrer » (un lien ouvert depuis une autre app)
apporte 2 409 visites de fiche et 123 téléchargements sur 211, dont environ 2 369 visites et 108 téléchargements
entre le 5 juin et le 2 septembre, surtout aux États-Unis (1 071 visites) **[mesuré]**. L'app d'origine n'est pas
identifiable dans App Store Connect **[inconnu]** : promo croisée d'une autre app du catalogue, lien partagé ou
mise en avant tierce. Conséquence : le premier canal historique de Ten Go est le lien depuis une autre app, ce qui
fait de la promotion croisée (§ 7) le levier d'acquisition le mieux étayé. La baisse organique réelle est plus
modérée : 23 → 13 téléchargements sur 28 jours, dont « autre app » 9 → 3.

### 1.3 Deux renommages ont déjà coûté des apparitions

Expériences n° 19 (26 septembre) et n° 25 (1er octobre) : verdict négatif sur les apparitions (−21 % et −42 % contre
le reste du catalogue). L'expérience n° 80 (fiche 4.0, 10 novembre) est non concluante à 14 jours (apparitions −23 %),
la n° 90 (21 novembre) est en cours de mesure jusqu'au **19 décembre**. Conséquence : ne pas empiler un nouveau
changement de nom avant cette date, et ne renommer qu'une fiche à la fois.

### 1.4 Google Play : l'app est bien classée en « Word »

Vérifié sur la fiche publique : `"applicationCategory":"GAME_WORD"` **[mesuré]**. Ten Go apparaît donc parmi les jeux
de mots et pas parmi les casse-tête. C'est une cause plausible des 3 installations en 28 jours et de l'absence du
top 30 sur 59 recherches testées le 9 novembre. **Corrigé dans la Play Console le 3 décembre** : catégorie
« Réflexion » (Puzzle) et tags Casse-tête, Casse-tête logique, Entraînement cérébral, Jeux très grand public,
Réflexion (avant : « Jeux de lettres », « Jeu d'alignement »). Le changement est **enregistré mais pas encore envoyé
en examen** : la console exige d'abord la déclaration du statut de professionnel au niveau de l'appli (déclaration
légale, laissée à Nicolas), puis « Envoyer 1 modification pour examen ». Journalisé dans l'expérience n° 107.

### 1.5 Monétisation : un revenu par actif élevé, porté par des sessions très longues

iPhone, 28 jours jusqu'au 29 novembre **[mesuré]** :

- 5,81 € (contre 1,86 €), 949 affichages, eCPM 6,13 € (repère catalogue 10,35 €), remplissage 76 %.
- Par format : plein écran 738 affichages / 5,20 € (7,05 € pour 1 000) ; interstitiel récompensé 209 / 0,58 €
  (2,80 € pour 1 000) ; vidéo récompensée 2 / 0,03 €.
- **14,7 publicités par actif et par jour** (repère 0,95), 49 minutes par session (repère 8), 91 % de sessions engagées.

Lecture : le revenu par actif ne vient pas d'un bon eCPM (il est sous le repère) mais du **temps de jeu** : environ une
publicité toutes les 7 minutes sur des sessions de 49 minutes. GA4 (§ 1.6) précise qui : **2 joueurs au Japon
totalisent 81 % du temps de jeu** des 28 derniers jours. C'est un signal de qualité du cœur de jeu pour qui franchit
le début, pas une preuve de rentabilité généralisable : le revenu par actif est celui de deux personnes.

Points vérifiés dans le code :

- La première expérience est protégée : aucun plein écran avant la 3e partie terminée de la première session, 150 s
  minimum entre deux (`InterstitialPolicy.cs`) ; consentement et pubs seulement après la première partie.
- L'alerte de l'audit hebdomadaire (« les vidéos récompensées passent par un format qui paie peu ») est **déjà
  corrigée dans la 4.0.1** : iOS charge une vraie vidéo récompensée (bloc `…/7989844573`). Les 209 affichages en
  « interstitiel récompensé » datent des versions antérieures. À confirmer sur les chiffres AdMob de décembre.
- Reste à comprendre : `rewarded_offer_view` 2 014, `rewarded_started` 259, `rewarded_completed` 118 (46 % des
  vidéos lancées). Abandon, vidéo indisponible ou mesure : inconnu.
- Aucun achat mesuré ; 38 joueurs ont vu l'offre « sans pub ».

### 1.6 Usage et rétention

- Firebase, 28 jours, toutes plateformes : 59 `first_open`, 46 joueurs ayant terminé une partie, 974 parties
  (21 par joueur), 31 joueurs ayant planté une graine, 25 ayant posé une fleur **[mesuré]**.
- Rétention semaine 4 à 4,5 % mais cohorte indiquée à 0 : **chiffre inexploitable**.

GA4 lu directement (propriété 544122730, 28 jours jusqu'au 2 décembre) **[mesuré]** ; ces chiffres remplacent les
agrégats ci-dessus quand ils diffèrent (comptage par utilisateur et non par appareil-jour) :

- 65 actifs, 58 nouveaux, 181 sessions. Les 58 nouveaux cumulent 13 199 s d'engagement (**3,8 minutes chacun**) ;
  17 joueurs revenants cumulent 411 081 s.
- **Japon : 2 actifs pour 344 118 s, soit 81 % du temps total.** France 15 actifs / 63 104 s, États-Unis 13 / 3 363 s.
  Le « Japon 29 » de l'audit agrégé comptait des actifs-jours, pas des personnes. Le japonais reste un marché à
  tester, mais la preuve repose sur deux joueurs.
- 18 actifs sans pays pour 12 s au total : robots ou tests, à exclure des taux.
- **Android ne retient pas** : 4.0.0, 20 actifs pour 2 370 s ; 4.0.1, 6 actifs pour 841 s (environ 2 minutes par
  joueur). iOS : 4.0.0, 9 actifs / 134 682 s ; 4.0.1, 9 / 141 688 s ; 3.2.0, 9 / 71 528 s.
- Actifs par semaine, semaines 45 à 49 : 20, 27, 13, 9, 3 (la dernière est incomplète).
- **Entonnoir d'activation : 58 `first_open` → 29 joueurs lancent une première partie → 15 la terminent (26 %).**
  `tutorial_complete` 9 joueurs, `tutorial_skip` 12 joueurs : plus de joueurs passent le tutoriel qu'ils ne le
  terminent. `app_remove` 11 (Android seulement).
- Boucle longue : `seed_planted` 12 joueurs, `flower_placed` 7, `daily_challenge_played` 3.
- Publicité : `rewarded_offer_view` 2 330 (12 joueurs), `rewarded_started` 245 (7), `rewarded_completed` 99 (4),
  `ad_impression` 1 627 (10 joueurs). `iap_tapped` 7 (2 joueurs), aucun achat.

Lecture : le problème n° 1 après le clic en recherche est **l'activation**, pas la rétention des joueurs engagés.
Un joueur sur deux ne lance pas de partie, un sur quatre en termine une. J1 et J7 par cohorte restent à lire une fois
la 4.0.2 diffusée (trop peu de joueurs par cohorte aujourd'hui pour un taux fiable).

### 1.7 Accès aux données

| Source | État |
|---|---|
| App Store Connect | accessible (plateforme AppCraft, entonnoir, sources, pays, expériences) |
| AdMob | accessible (revenus et formats) |
| Firebase / GA4 | **accessible depuis le 3 décembre** : propriété 544122730 (compte Analytics 398328898), compte de service `fastlane-deploy@mesappsios.iam.gserviceaccount.com` ajouté en Lecteur |
| Google Play | installations disponibles ; catégorie vérifiée sur la fiche publique |

Lecture : `python3 -I ~/.claude/skills/ga-analytics/scripts/ga.py query 544122730 '<requête>'`. Aucune dimension
personnalisée n'est encore déclarée (§ 6).

## 2. Écarts entre les recommandations de départ et l'existant

| Recommandation | Constat | Décision |
|---|---|---|
| Titre EN « Ten Go: Make 10 Number Puzzle » | C'est déjà le titre **Google Play**. Sur iOS, le nom actuel « Make 10 Number Chain » porte la seule position correcte (« number chain » 26e) ; « number puzzle » a une difficulté de 96 | Garder le nom iOS US ; changer le sous-titre |
| Sous-titre EN « Relaxing math & logic game » | « math », « game », « puzzle » déjà dans la fiche sans aucun rang | Préférer « Add to 10: Cozy Brain Puzzle » : « add to 10 » a une popularité de 47 pour une difficulté de **24**, la meilleure cible relevée |
| Titre FR « Ten Go : Puzzle de chiffres » | « puzzle de chiffres » : popularité 5. « jeu de chiffres » 25, « jeu zen » 64 | « Ten Go : Jeu de Chiffres Zen », seul renommage proposé (la France pèse 208 apparitions : risque faible) |
| Sous-titre FR « Calcul mental sans pression » | « calcul mental » : popularité 68, difficulté 62, ton conforme au positionnement | Retenu tel quel |
| Titre et sous-titre JA proposés | Cohérents ; le nom actuel vise 数字パズル (sūji pazuru — puzzle de chiffres) et 脳トレ (nōtore — entraînement cérébral), difficulté 87-88, aucun rang | Retenus, avec les termes « somme de 10 » déplacés dans les mots-clés |
| Catégorie Android « Word » | Confirmé | Passer en Puzzle |
| 5 modes | Vrai : libre, Défi du jour, Rush, Duel, Puzzles | – |
| Captures : séquence en 7 temps | Un générateur existe (`StoreShots` + `unity/.store-screenshots`, 15 langues). La 3e capture montre des **statistiques** (« Watch your brain level up ») et la 7e la boutique | Réordonner, pas refaire (§ 5) |
| Événements analytics | 9 sur 13 existaient sous un autre nom ; 4 manquaient | Ajoutés sans doublon (§ 6) |
| Promotion croisée | Un seul composant existe : la carte « Découvrez Binero » de Zellige | Le généraliser (§ 7) |
| Vidéos | 11 publicités TikTok existent mais montrent l'**ancienne** interface (septembre, avant la refonte 4.0) | À recapturer sur la 4.0 (§ 8) |
| « Ne pas augmenter la pression publicitaire » | 14,7 pubs par actif et par jour : déjà très élevé | Aucun ajout ; surveiller plutôt la complétion des vidéos |
| Demande de note | Faite après chaque victoire sauf la toute première partie (`GameController.End.cs`), limitée par le système | Correct. 1 seule note en France, 0 aux États-Unis : voir action A8 |

Positionnement « Cozy Brain Puzzle » : cohérent avec les données (sessions de 49 minutes, mode libre sans chrono,
kalimba, fleurs). Une réserve : le mode Rush (60 secondes) contredit « no timer » s'il est montré dans les premières
captures. Écrire « no timer in free play » ou garder Rush hors des trois premières images.

## 3. Actions classées

Impact, effort et risque de 1 (faible) à 3 (fort). Confiance : niveau de preuve.

| # | Action | Impact | Effort | Risque | Confiance | Statut |
|---|---|---|---|---|---|---|
| A1 | Play : catégorie Word → Puzzle, tags | 3 | 1 | 1 | haute (constat vérifié) | **enregistré** le 3 déc. ; envoi en examen bloqué par la déclaration de statut professionnel (Nicolas) |
| A2 | Instrumenter l'entonnoir d'activation | 2 | 1 | 1 | haute | **fait**, commit `af62dbc` ; 4.0.2 en test : Android (20) piste interne, iOS (285) TestFlight |
| A3 | Rétablir la lecture GA4 | 2 | 1 | 1 | haute | **fait** le 3 déc. |
| A4 | Texte promotionnel iOS « Connect. Make 10. Relax. » (modifiable sans revue, non indexé) | 1 | 1 | 1 | moyenne | **en ligne** le 3 déc. sur la 4.0.1 (EN ×4, FR, JA), expérience n° 107 |
| A5 | Réordonner les captures (règle visible, pas de stats en 3e) | 3 | 2 | 1 | moyenne (taux de clic 1,2 %) | plan prêt, rendu à valider |
| A6 | Sous-titres et mots-clés FR / EN / JA, nom FR et JA | 3 | 1 | 2 | moyenne | fichiers prêts ; **pas avant le 19 décembre** |
| A7 | Promotion croisée depuis Zellige et Binero | 2 | 2 | 1 | moyenne (« autre app » convertit à 75 %) | spécification prête |
| A8 | Demande de note mieux placée (après record ou grille vidée) | 1 | 1 | 1 | faible | à décider après mesure |
| A9 | Vidéos courtes sur la 4.0, 3 par semaine | 2 | 3 | 1 | faible (canal non prouvé en organique) | scripts prêts |
| A10 | Vérifier la complétion des vidéos récompensées | 2 | 1 | 1 | moyenne | Ad Inspector sur appareil |
| – | Nouvelles fonctionnalités, plus de pubs, acquisition payante | – | – | – | – | **écartées** tant que J1, J7 et LTV sont inconnus |

## 4. Métadonnées ASO

Fichiers au format fastlane dans `marketing/aso/2026-12-cozy/` (`ios/<langue>/{name,subtitle,keywords,promotional_text}.txt`,
`android/<langue>/{title,short_description}.txt`), longueurs vérifiées. Ils ne remplacent pas encore
`unity/fastlane/metadata`, qui reste le miroir de ce qui est en ligne. Pour appliquer : copier les fichiers, journaliser
l'expérience (skill `aso-experiences`), puis `deliver` avec la prochaine version.

### iOS

| Langue | Champ | Actuel | Proposé | Car. |
|---|---|---|---|---|
| en-US | Nom | Ten Go: Make 10 Number Chain | inchangé | 28/30 |
| en-US | Sous-titre | Ten Pair Math Puzzle Game | **Add to 10: Cozy Brain Puzzle** | 28/30 |
| en-US | Mots-clés | numbers,match,sum,add,addition,brain,logic,offline,daily,challenge,connect,relaxing,zen,duel,mental | sum,connect,match,relaxing,logic,math,zen,calm,daily,offline,merge,link,pair,addition,mental,game | 97/100 |
| en-GB, AU, CA | Nom | Ten Go: Number Match Puzzle | inchangé | 27/30 |
| en-GB, AU, CA | Sous-titre | Make 10 Chains, Calm Math Game | **Make 10: Relaxing Sum Chains** | 28/30 |
| en-GB, AU, CA | Mots-clés | sum,add,pair,brain,logic,offline,daily,challenge,connect,link,merge,relaxing,zen,duel,level,numbers | add,cozy,cosy,brain,logic,connect,link,merge,zen,calm,daily,offline,maths,mental,pair,ten,game | 94/100 |
| fr-FR | Nom | Ten Go : Jeu de Maths Addition | **Ten Go : Jeu de Chiffres Zen** | 28/30 |
| fr-FR | Sous-titre | Casse-tête de calcul mental | **Calcul mental sans pression** | 27/30 |
| fr-FR | Mots-clés | chiffre,nombres,logique,reflexion,cerveau,puzzle,sans,wifi,connexion,somme,faire,10,chaine,duel,zen | puzzle,casse,tete,nombres,logique,reflexion,cerveau,relaxant,somme,addition,faire,10,relier,maths | 97/100 |
| ja | Nom | Ten Go 数字パズル 脳トレ | **Ten Go - 10を作る数字パズル** (jū o tsukuru sūji pazuru — le puzzle de chiffres où l'on fait 10) | 19/30 |
| ja | Sous-titre | メイクテン：足して10のテンパズル | **つなげて10！毎日楽しむ脳トレ** (tsunagete jū! mainichi tanoshimu nōtore — relie pour faire 10 ! l'entraînement cérébral de chaque jour) | 15/30 |
| ja | Mots-clés | (voir fiche) | テンパズル,メイクテン,足して10,make10,ナンバーチェーン,数字つなぎ,10パズル,足し算,暗算,計算,癒し,リラックス,暇つぶし,頭の体操,論理,集中,オフライン,毎日,シンプル | 94/100 |

Mots-clés japonais, dans l'ordre : ten pazuru (puzzle de dix), meiku ten (make ten), tashite jū (additionner pour
faire 10), make10, nanbā chēn (number chain), sūji tsunagi (relier les chiffres), jū pazuru (puzzle de 10), tashizan
(addition), anzan (calcul mental), keisan (calcul), iyashi (apaisement), rirakkusu (détente), himatsubushi
(passe-temps), atama no taisō (gymnastique de l'esprit), ronri (logique), shūchū (concentration), ofurain (hors
ligne), mainichi (chaque jour), shinpuru (simple).

Règles appliquées : aucun mot du nom ou du sous-titre répété dans le champ mots-clés ; retrait de « duel », « wifi »,
« connexion », « challenge », « level », jamais classés ; aucune marque concurrente.

Textes promotionnels (170 caractères au plus, modifiables à tout moment) :

- EN : « Connect. Make 10. Relax. One simple rule, endless possibilities: link bubbles that add up to 10, grow ×3 flowers
  and clear the board. No timer, no pressure. »
- FR : « Reliez. Faites 10. Respirez. Une seule règle, mille possibilités : reliez les bulles qui font 10, faites éclore
  des fleurs ×3 et videz la grille, sans chrono. »
- JA : つなげて、10を作って、ひと息。… (tsunagete, jū o tsukutte, hitoiki — relie, fais 10, souffle ; suite dans le fichier).

### Google Play

| Langue | Champ | Actuel | Proposé | Car. |
|---|---|---|---|---|
| en-US, GB, AU, CA | Titre | Ten Go: Make 10 Number Puzzle | inchangé | 29/30 |
| en | Description courte | Connect numbers that add up to 10: a relaxing sum 10 puzzle and brain game | Connect numbers, make 10 and clear the board in a relaxing daily puzzle. | 72/80 |
| fr-FR | Titre | Ten Go: Faire 10, Casse-tête | Ten Go : Jeu de chiffres zen | 28/30 |
| fr-FR | Description courte | Reliez les chiffres pour faire 10 : un jeu de chiffres zen et du calcul mental | Reliez les chiffres, faites 10 et videz la grille. Un puzzle zen et malin. | 74/80 |
| ja-JP | Titre | Ten Go: 足して10の数字パズル 脳トレ | inchangé | 23/30 |
| ja-JP | Description courte | (actuelle, 64 car.) | 数字をつなげて10を作ろう。毎日遊べる、癒やしの数字パズル。ルールはひとつ、時間制限なしでのんびり脳トレ。(relie les chiffres pour faire 10 ; un puzzle apaisant jouable chaque jour ; une seule règle, sans limite de temps) | 53/80 |

Le japonais est à faire relire par un natif avant publication (déjà noté pour la fiche 4.0).

### Marché japonais

Recherche 10を作る (jū o tsukuru — faire 10) sur l'App Store japonais **[mesuré]** : 数学クイズ Make10 (sūgaku kuizu —
quiz de maths, 2 432 notes, catégorie Éducation), Let's10! (3 794), Ten Crush (14 934), たして10にするパズル「タシテケス」
(tashite jū ni suru pazuru « Tashitekesu » — le puzzle où l'on additionne pour faire 10, 1 327), et plusieurs petits
titres de moins de 100 notes (なぞって１０！ nazotte jū — trace pour faire 10 ; テンパズル - 10を作る計算ゲーム ten pazuru —
jeu de calcul). La requête est tenue par des apps modestes : une place dans les 20 premiers est réaliste.
数字パズル (sūji pazuru) est tenu par Easybrain et consorts (plus de 200 000 notes) : hors de portée.

りんごゲーム (ringo gēmu — « jeu de la pomme », surnom du genre Fruit Box) a une popularité de 80 pour une difficulté
de 65. Ten Go n'a ni pommes ni sélection rectangulaire : **ne pas l'utiliser** dans le nom, le sous-titre ou les
captures. L'angle honnête pour ce public est dans les vidéos (« si tu aimes faire 10, essaie de les relier »).

## 5. Captures d'écran

État actuel (direction « Crème », 7 captures, iPhone 6,9", iPad 13", tablette Android, 15 langues) :
1 chaîne « Link. Make 10. », 2 fleur ×3, 3 « Your brain » (statistiques), 4 fin de partie « 41 ways to make 10 »,
5 Défi du jour, 6 menu « 4 ways to play », 7 boutique.

Constats : la qualité graphique est bonne et les captures sont de vraies images du jeu. Trois défauts pour la
vignette de recherche, qui ne montre que les trois premières :

1. La 1re capture ne montre pas l'addition : la chaîne tracée (2+1+2+2+3) ne se lit pas comme « = 10 ».
2. La 3e est un écran de statistiques, sans gameplay.
3. L'accroche occupe peu de place : sous-titre petit, titre sur deux lignes dans un tiers de l'image.

Séquence proposée (identifiants du générateur entre parenthèses ; accroches à 3 mots au plus) :

| # | Image | EN | FR | JA |
|---|---|---|---|---|
| 1 | Chaîne courte lisible avec la pastille de somme « 3 + 7 = 10 » (`01_chain`, chemin de 2 ou 3 bulles) | **MAKE 10** · Connect the numbers | **FAITES 10** · Reliez les chiffres | **つないで10** (tsunaide jū — relie pour faire 10) |
| 2 | Longue chaîne et fleur ×3 (`02_flower`) | **GO LONG** · Bigger chains, ×3 flowers | **VISEZ LONG** · Fleurs ×3 | **長いほど高得点** (nagai hodo kōtokuten — plus c'est long, plus ça rapporte) |
| 3 | Grille presque vide, dernière chaîne (nouvelle mise en scène de `01_chain`, score élevé) | **CLEAR THE BOARD** · Can you? | **VIDEZ LA GRILLE** · Y arriverez-vous ? | **盤面をクリア** (banmen o kuria — vide la grille) |
| 4 | Partie libre, ambiance calme (thème pastel) | **NO TIMER** · Play at your pace | **SANS CHRONO** · À votre rythme | **時間制限なし** (jikan seigen nashi — sans limite de temps) |
| 5 | Défi du jour (`05_daily`) | **A DAILY PUZZLE** · Same grid for all | **UN DÉFI PAR JOUR** · La même grille pour tous | **毎日チャレンジ** (mainichi charenji — défi quotidien) |
| 6 | Fin de partie avec « Graine plantée, éclot dans 4 h » (`04_end`) | **GROW YOUR FLOWERS** · Come back to bloom | **FAITES POUSSER** · Revenez cueillir | **花を育てよう** (hana o sodateyō — fais pousser tes fleurs) |
| 7 | Thèmes (`07_shop`, onglet Thèmes) | **YOUR STYLE** · Pastel, forest, night… | **VOTRE STYLE** · Pastel, forêt, nuit… | **自分好みに** (jibun-gonomi ni — à ton goût) |

L'écran « Your brain » et le menu des modes sortent de la séquence (ils peuvent rester en 8e image sur Play).

Mise en œuvre, sans nouvel outil : (a) dans `StoreShots.cs`, ajouter une mise en scène « grille presque vide » et
raccourcir le chemin de `01_chain` pour que la pastille de somme soit visible ; (b) dans
`unity/.store-screenshots/manifest.json`, réordonner et remplacer les accroches ; (c) agrandir le titre dans
`compose.html`. Rendu à valider sur maquette avant envoi (skill `store-screenshots`). Effort estimé : une demi-journée.

## 6. Instrumentation analytics

Correspondance entre les événements demandés et le jeu (`AnalyticsCatalog.cs`) :

| Mesure demandée | Événement du jeu | État |
|---|---|---|
| tutorial_start | `tutorial_begin` (first_run) | **ajouté** |
| tutorial_complete | `tutorial_complete`, `tutorial_skip` (step) | existait |
| first_chain_completed | `first_chain_complete` (mode, length, seconds_since_first_open) | **ajouté** |
| première partie lancée | `first_game_start` (seconds_since_first_open) | existait |
| first_game_completed | `first_game_complete` (score, success, seconds) + propriété `first_game_done` | existait |
| second_game_started | `second_game_start` (mode, seconds_since_first_open) | **ajouté** |
| game_started | `level_start` (level_name) | **ajouté** (nom recommandé par GA4) |
| game_completed | `level_end` (level_name, success, score) | existait |
| daily_challenge_started | `level_start` avec level_name = daily | couvert |
| daily_challenge_completed | `daily_challenge_played` (score) | existait |
| seed_planted | `seed_planted` (power, strengthened) | existait |
| seed_hatched / flower_collected | `flower_placed` (power) : la fleur éclose est cueillie et posée à la partie suivante | existait ; un seul événement suffit, l'éclosion elle-même se produit hors de l'app |
| fleur utilisée | `flower_used` (power, length) | existait |
| ad_impression | `ad_impression` (ad_format, ad_unit_name, value, currency) | existait |

Les quatre ajouts (commit `af62dbc`) : une seule émission par installation pour les événements « first » et
« second », joueurs déjà installés non mesurés, aucun doublon avec `first_game_*`. Tests : 266 EditMode et 47 PlayMode
verts. Ils n'arriveront dans les données qu'avec une version 4.0.2.

Angles morts restants :

- Rétention J1/J7/J30 par cohorte : lisible dans GA4 depuis le 3 décembre, mais cohortes trop petites pour conclure.
- Paramètres à déclarer comme dimensions personnalisées dans GA4 (non rétroactif) : `level_name`, `mode`,
  `placement`, `ad_format`, `source`, `step`, `seconds_since_first_open` (métrique), `length` (métrique).
- Temps de la première chaîne **dans le tutoriel** : non mesuré (seulement en partie réelle).
- Durée de session et parties par session : fournies par GA4 (`user_engagement`, `level_end` par session).

Entonnoir à suivre dès la 4.0.2 : `first_open` → `tutorial_begin` → `tutorial_complete` → `first_chain_complete` →
`first_game_complete` → `second_game_start` → `seed_planted` → `flower_placed` (retour) → `daily_challenge_played`.

## 7. Promotion croisée

Existant : Zellige affiche sur son écran de victoire une carte « Découvrez Binero »
(`Zellige/unity/…/CrossPromo.cs`, `VictoryPage.cs`) : au plus une fois par 7 jours, silence de 30 jours après un
refus, liens `?ct=crosspromo_…` (iOS) et `referrer=utm_…` (Play), événements `cross_promo_impression` et
`cross_promo_click` (source_app, target_app, placement). Aucun autre jeu n'en a, aucune configuration partagée.

Proposition, par ordre d'effort :

1. **Zellige → Ten Go** (0,5 jour) : rendre la carte paramétrable (cible, textes, liens) et alterner Binero et Ten Go.
   Zellige et Ten Go partagent le public « puzzle calme ».
2. **Binero → Ten Go** (0,5 jour) : même carte dans les feuilles de Binero, en fin de grille seulement, jamais pendant
   une partie. Binero est le jeu le plus rentable : une fois par 7 jours au plus, et retrait si la rétention bouge.
3. **Mêliz, Glowmi, Capsule Collector** : une ligne « Nos autres jeux » dans les réglages (aucune interruption).
4. Plus tard seulement : une liste d'apps servie par `appcraft31.app` pour changer les cibles sans mise à jour.

Mesure : `cross_promo_impression` et `cross_promo_click` côté source ; côté cible, « App referrer » dans App Store
Connect (3 téléchargements pour 4 visites sur 30 jours : la meilleure source en conversion) et le jeton `ct` dans les
rapports de campagne ; sur Play, `utm_campaign` dans le rapport d'acquisition. L'installation n'est attribuable que
par ces deux rapports, pas par joueur.

## 8. Dix scripts de vidéos courtes

Format commun : 9:16, 1080 × 1920, 10 à 20 secondes, gameplay dès la première image, sons du jeu (kalimba) sans
voix, texte incrusté de 6 mots au plus, carte finale d'une seconde « Ten Go — free on iOS & Android ». À capturer
sur la **4.0** : les 11 vidéos de `marketing/tiktok/out` montrent l'ancienne interface.

| # | Accroche (0–1 s) | Déroulé | Texte incrusté | Fin |
|---|---|---|---|---|
| 1 | « Can you make 10? » | Grille pleine, 2 s d'attente, le doigt trace 3+7, puis 2+5+3, puis 1+1+2+6 | « 3+7 » → « 2+5+3 » → « 1+1+2+6 » | « One rule. » |
| 2 | « Find the longest chain » | Arrêt sur image 3 s, puis une chaîne de 7 bulles, fleur ×3 | « Found it? » | Score qui monte |
| 3 | « Can you clear this board? » | 8 bulles restantes, 3 coups, grille vidée, bonus | « 3 moves left » | « Perfect. » |
| 4 | « Only one move works » | Puzzle à solution unique, mauvais essai secoué, puis le bon | « Not that one. » | « Puzzle 12/20 » |
| 5 | « A puzzle to relax your brain » | 15 s de chaînes fluides, aucun texte après l'accroche, son seul | – | Fleur qui éclot |
| 6 | « Easy to learn » → « hard to master » | 3+7 lent, coupe, enchaînement rapide ×3 | deux cartons | Record battu |
| 7 | « Today's number challenge » | Défi du jour, grille du jour, premier coup montré | date du jour | « Same grid for everyone » |
| 8 | « Satisfying number combos » | Montage de 5 éclosions de fleurs calées sur les notes | – | « ×3 » |
| 9 | « Can you beat 4,960? » | Fin de partie, score, retour sur les 3 meilleurs coups | « My best: 4,960 » | « Your turn » |
| 10 | « There's a hidden 10 here » | Zoom lent sur un coin de grille, 3 s, révélation de la chaîne en diagonale | « See it? » | Chaîne tracée |

Légendes et mots-dièse :

- EN : « One rule: make 10. How far can you go? » — #puzzlegame #numbergame #make10 #braingame #cozygames #satisfying
- FR : « Une seule règle : faire 10. Vous tenez combien de coups ? » — #jeumobile #cassetete #calculmental #jeuzen #puzzle
- JA : 「10を作るだけ。どこまで続く？」(jū o tsukuru dake. doko made tsuzuku? — il suffit de faire 10, jusqu'où iras-tu ?) —
  #脳トレ (nōtore — entraînement cérébral) #数字パズル (sūji pazuru — puzzle de chiffres) #暇つぶし (himatsubushi —
  passe-temps) #メイクテン (meiku ten — make ten) #パズルゲーム (pazuru gēmu — jeu de puzzle)

Les vidéos 1, 3, 7 et 10 se déclinent en japonais en changeant seulement le carton d'accroche :
10、作れる？ (jū, tsukureru? — tu peux faire 10 ?), この盤面、消せる？ (kono banmen, keseru? — tu peux vider cette grille ?),
今日のチャレンジ (kyō no charenji — le défi du jour), 隠れた10を探せ (kakureta jū o sagase — trouve le 10 caché).

Capture automatique : `Autopilot.cs` joue déjà chaque mode en batchmode avec une horloge avancée image par image
(`FxTime`) et des grilles à graine fixe. Lui ajouter une option `-record <mode> -seed <n>` qui écrit une image par
pas de 1/60 s dans `Logs/video/`, puis assembler avec ffmpeg et rendre le son par `marketing/tiktok/sfx_render`
(le jeu synthétise tout, la capture d'écran est muette). Effort : 1 à 1,5 jour, sans toucher au code du jeu.
`marketing/tiktok/build-ad.sh` (incrustation, carte finale) reste valable.

## 9. Feuille de route

| Jours | Technique | Commercial | Qui valide |
|---|---|---|---|
| 1–3 (3–5 déc.) | Fait : audit, entonnoir d'activation, métadonnées prêtes. Fait aussi le 3 déc. : accès GA4, 4.0.2 en test (Android 20, iOS 285). À faire : dimensions personnalisées | Fait : texte promotionnel iOS, catégorie et tags Play enregistrés. **À faire : déclaration de statut professionnel puis envoi en examen** | Nicolas (console) |
| 4–7 (6–9 déc.) | Captures : nouvelle mise en scène et réordonnancement ; version 4.0.2 (analytics seulement) en test interne | Bilan Play prévu le 7 décembre (expérience n° 80) ; maquettes de captures à valider | Nicolas |
| 8–14 (10–16 déc.) | Option `-record` de l'Autopilot ; carte de promo croisée Zellige → Ten Go | 3 premières vidéos (n° 1, 3, 5) en EN et JA ; 4.0.2 en production si le test interne est propre | Nicolas avant chaque publication |
| 15–21 (17–23 déc.) | Carte Binero → Ten Go | **19 décembre** : clôture des expériences n° 80 et 90, puis envoi des sous-titres, mots-clés et captures (une expérience journalisée) ; 3 vidéos par semaine | Nicolas |
| 22–30 (24 déc. – 2 janv.) | Rien de nouveau | Lecture des cohortes 4.0.2 : entonnoir, J1, J7 ; revenu par actif sur la 4.0.x seule ; décision sur la suite | – |

Règle de décision au jour 30 : si moins de 60 % des nouveaux joueurs terminent une première partie, travailler le
tutoriel ; si ce taux est bon mais que moins de 40 % lancent une deuxième partie, travailler l'écran de fin ; si
l'activation est bonne et J1 sous 20 %, travailler le retour (graines, notification d'éclosion, défi du jour).
Aucune fonctionnalité avant ce constat.

## 10. Tableau de bord

| Indicateur | Source | Valeur au 3 déc. | Cible 30 j |
|---|---|---|---|
| Apparitions en recherche (28 j) | App Store Connect | 2 612 | stable ou en hausse |
| Visites de fiche / apparitions en recherche | App Store Connect | 1,2 % | 2,5 % |
| Téléchargements / visites | App Store Connect | 25 % | au moins 25 % |
| Premiers téléchargements iOS (28 j) | App Store Connect | 13 | 60 à 100 (cible ambitieuse : 30 serait déjà un succès) |
| Installations Android (28 j) | Play Console | 3 | 20 à 40 |
| Mots dans le top 10 avec popularité ≥ 40 | plateforme ASO | 0 | 2 (« add to 10 », ナンバーチェーン) |
| Actifs par jour | Firebase | 3,6 | 10 à 15 |
| Tutoriel terminé / commencé | `tutorial_complete` / `tutorial_begin` | non mesuré | 80 % |
| Temps médian jusqu'à la première chaîne | `first_chain_complete` | non mesuré | à établir |
| Première partie terminée / `first_open` | `first_game_complete` | 26 % (15 sur 58, GA4) | 60 % |
| Deuxième partie lancée / première terminée | `second_game_start` | non mesuré | 50 % |
| Joueurs qui posent une fleur / qui plantent une graine | `flower_placed` / `seed_planted` | 25 / 31 joueurs | suivre |
| Rétention J1, J7, J30 | GA4 | cohortes trop petites | J1 25 % |
| Temps d'engagement par nouveau joueur | GA4 | 3,8 min sur 28 j | 10 min |
| Part du temps de jeu des 2 premiers joueurs | GA4 | 81 % | sous 50 % |
| Publicités par actif et par jour | AdMob / Firebase | 14,7 | ne pas augmenter |
| eCPM par format et par pays | AdMob | 6,13 € global | suivre, vidéo récompensée à part |
| Vidéos récompensées terminées / lancées | `rewarded_completed` / `rewarded_started` | 46 % | comprendre l'écart |
| Revenu pour 1 000 actifs-jours, 4.0.x seule | AdMob / Firebase | 90 € (toutes versions, très peu de joueurs) | à réévaluer |
| Revenus AdMob (28 j) | AdMob | 6,64 € | 10 à 25 € |
| Clics de promo croisée | `cross_promo_click`, « App referrer » | 3 téléchargements | 10 |
| Budget publicitaire | – | 0 € | 0 € |

Réserve sur les cibles : passer de 13 à 60 téléchargements iOS en 30 jours suppose que la recherche se mette à
fonctionner. Les leviers de ce plan (clic en recherche ×2, promo croisée, catégorie Play) rendent 25 à 40 plausible ;
au-delà, il faut qu'une vidéo prenne.
