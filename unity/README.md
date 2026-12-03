# tenGO — Unity

Réécriture en C# / Unity 6 de tenGO, pour remplacer les deux apps natives par une seule base :
- iOS : Swift + SpriteKit, archivé dans `~/StudioProjects/Archives/tenGO/ios/`, qui sert de référence ;
- Android : Kotlin + Compose, archivé dans `~/StudioProjects/Archives/tenGO/android/`.

Version visée : 4.0.0, en parité stricte avec la 3.3.0. Avancement dans `MIGRATION.md`, correspondances et règles dans `CONVENTIONS.md`.

## Prérequis

- Unity **6000.6.8f1** (`/Applications/Unity/Hub/Editor/6000.6.8f1`), avec les modules iOS et Android.
- Une licence Unity active sur la machine. La licence Personal suffit, y compris en batchmode.

## Commandes

Toutes les commandes passent par le verrou `Logs/unity.lock`, qui garantit une seule instance d'Unity à la fois sur le projet.

| Commande | Effet |
|---|---|
| `Tools/compile_check.sh` | Compile le projet. En cas d'échec : code de sortie non nul et liste des erreurs `CS` (journal `Logs/compile.log`) |
| `Tools/run_tests.sh [EditMode\|PlayMode\|all] [filtre]` | Lance les tests NUnit, résultats dans `Logs/tests/` |
| `Tools/unity.sh <Namespace.Classe.Méthode> [args]` | Lance une méthode d'éditeur en batchmode (journal `Logs/unity_<Méthode>.log`) |
| `Tools/unity.sh TenGo.Editor.ProjectSetup.Apply` | Réapplique les réglages du Player, les polices TMP, le matériau et la scène de démo |
| `Tools/unity.sh TenGo.Editor.Captures.GlowDemo` | Rend la scène de démo dans `Logs/captures/glow_demo.png` |
| `Tools/unity.sh TenGo.Editor.NativeSetup.Apply` | Symboles `TENGO_*`, ids AdMob, gabarits Gradle, copie de la configuration Firebase depuis `config/` (jamais versionnée) |
| `Tools/unity.sh TenGo.Editor.BuildAndroidDev.Run -buildTarget Android` | APK de développement `com.appcraft31.tengo.unitydev` (émulateur uniquement) |
| `Tools/unity.sh TenGo.Editor.BuildAndroidRelease.Run -buildTarget Android` | AAB de production signé `Builds/Android/tengo-<version>-<versionCode>.aab` (`com.appcraft31.tengo`, IL2CPP ARM64, symboles natifs inclus), clé d'upload lue dans `config/keystore.properties` au moment du build, jamais enregistrée. Validation : `play-upload --track internal` depuis `unity/` (`.play-deploy.json`), métadonnées dans `fastlane/metadata/android` |
| `Tools/unity.sh TenGo.Editor.BuildIos.Run -buildTarget iOS` | Projet Xcode dans `Builds/iOS` (pods installés par l'EDM) |
| `Tools/unity.sh TenGo.Editor.BuildIos.Release -buildTarget iOS` | Projet Xcode de production. Envoi TestFlight (vérifié le 03/12/2026 avec la 4.0.2 (285)) : `xcodebuild archive -workspace Builds/iOS/Unity-iPhone.xcworkspace -scheme Unity-iPhone -archivePath Builds/tenGO-<version>-<build>.xcarchive IPHONEOS_DEPLOYMENT_TARGET=15.0 -allowProvisioningUpdates` (sans `IPHONEOS_DEPLOYMENT_TARGET`, les pods en 12.0/13.0 sont refusés par Xcode), puis `xcodebuild -exportArchive` avec un `ExportOptions.plist` (`method` app-store-connect, `destination` upload, `teamID` JDKABK93UH) et la clé App Store Connect hors dépôt. Le build régénère scènes et `ProjectSettings` : ne pas les committer |
| `Tools/fetch_packages.sh` | Télécharge les archives Firebase dans `Packages/tarballs/` (lancé tout seul au premier usage) |

Variables d'environnement :
- `UNITY` : chemin de l'exécutable d'Unity ;
- `UNITY_LOCK_TIMEOUT` : attente maximale du verrou, 3600 s par défaut.

## Organisation

```
Assets/
  Scripts/Core/        TenGo.Core : logique pure, sans UnityEngine
  Scripts/             TenGo : jeu (Rendering, Units, Palette)
  Editor/              TenGo.Editor : ProjectSetup, Captures
  Tests/EditMode/      TenGo.Tests.EditMode (Core)
  Tests/PlayMode/      TenGo.Tests.PlayMode (jeu)
  Resources/Shaders/   GlowCircle.shader (cercle SDF)
  Resources/Materials/ GlowCircle.mat
  Fonts/               Nunito (Regular → Black) + SDF TMP dynamiques, licence OFL
  Scenes/GlowDemo.unity
  Settings/            URP (UniversalRP, Renderer2D)
  TextMesh Pro/        ressources essentielles de TMP
Tools/                 scripts batchmode et verrou (lib/unity_lock.zsh)
```

## Réglages

- **Identité** : nom « tenGO », société AppCraft31, identifiants `com.appcraft31.tengo` (Android) et `AppCraft31.tenGO` (iOS), ceux des apps en ligne.
- **Version** : 4.0.0, versionCode 18, build iOS 283.
- **Plateformes** :
  - portrait seulement ;
  - iOS 15 minimum, sur iPhone et iPad ;
  - Android API 26 minimum (plancher d'Unity 6.6, l'app native était à 24), cible la plus récente installée ;
  - IL2CPP, ARM64, AAB.
- **Rendu** : URP avec renderer 2D, espace linéaire, sans post-traitement ni écran de démarrage Unity.

Le squelette vient de l'étape 1 du portage d'Orbis (`~/StudioProjects/En_developpement/Orbis_Unity`, commit `7a4c147`). Les services de publication reprendront ceux de Binero (`~/StudioProjects/Multistore/binero/binero_Unity`).
