# Argumat Amont Prépa v1.3

![Capture d'écran de l'application](<Capture d'écran 2026-11-29 221547.png>)

Application Windows Forms (.NET Framework 4.7.2) pour préparer et dispatcher automatiquement des fichiers **PDF** et **DXF** vers la bibliothèque STECO à partir d’une nomenclature Excel.

## Fonctionnalités

- Chargement d’une nomenclature Excel (`.xlsx` / `.xls`).
- Sélection du dossier source contenant les plans Argumat.
- Paramétrage des colonnes Excel à utiliser :
  - colonne référence (création du dossier cible),
  - colonne nom de fichier PDF,
  - colonne nom de fichier DXF.
- Copie automatique des fichiers trouvés vers la bibliothèque STECO.
- Création des dossiers manquants dans la bibliothèque.
- Affichage d’un bilan :
  - nombre de lignes traitées,
  - nombre de dossiers créés,
  - nombre de PDF copiés,
  - nombre de DXF copiés.

## Principe de traitement

Pour chaque ligne de la nomenclature :

1. Lit la valeur de la colonne principale.
2. Prend les **6 derniers caractères** de cette valeur pour construire le nom du dossier cible.
3. Recherche les fichiers PDF et DXF (selon colonnes configurées) dans le dossier source, de manière récursive.
4. Copie les fichiers trouvés dans le dossier cible de la bibliothèque.

Le traitement s’arrête si la valeur de la colonne principale est `-----`.

## Prérequis

- Windows
- **.NET Framework 4.7.2**
- Microsoft Excel installé (interop utilisé par l’application)
- Accès en lecture/écriture aux dossiers source et bibliothèque

## Utilisation

1. Renseigner l’adresse de la bibliothèque (champ en haut de la fenêtre).
   - Valeur par défaut : `O:\3_Standards_Clients\Argumat\Bibliotheque`
2. Cliquer sur **Nomenclature Argumat à traiter** et choisir le fichier Excel.
3. Choisir le **dossier des plans fournis par Argumat**.
4. Vérifier les colonnes configurées (`colonne`, `PDF`, `DXF`).
5. Cliquer sur **Dispatcher dans Bibliothèque STECO**.
6. Consulter le résumé de fin de traitement.

## Notes

- Les copies remplacent les fichiers existants (`overwrite = true`).
- Les caractères invalides dans le nom de dossier cible sont nettoyés automatiquement.
- L’application termine les processus Excel en cours avant traitement (`EXCEL`).
