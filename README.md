# Réviser le code de la route

Application pour s'entraîner à l'épreuve théorique du permis B (France). L'application tient dans un seul fichier et fonctionne sans installation ni connexion internet.

## Utilisation

### Windows

Téléchargez [CodeDeLaRoute.exe](https://github.com/bastian42330/code-de-la-route/raw/main/CodeDeLaRoute.exe) (environ 14 Mo) et ouvrez-le. L'application s'affiche dans sa propre fenêtre, avec Microsoft Edge ou, à défaut, le navigateur par défaut. Elle utilise un profil Edge séparé : vos réglages Edge ne changent pas, et la progression est propre à l'exe.

L'exe n'est pas signé : Windows peut afficher un avertissement au premier lancement. Le code du lanceur est dans [windows/Lanceur.cs](windows/Lanceur.cs), et `windows/construire.ps1` permet de refaire l'exe. Relancez ce script après chaque modification de `code-de-la-route.html`.

### Autres systèmes

1. Téléchargez `code-de-la-route.html` (environ 18 Mo).
2. Ouvrez-le dans un navigateur récent.

En ligne (par exemple avec GitHub Pages), l'application peut aussi être installée sur un téléphone et s'ouvrir sans connexion après la première visite.

La progression est enregistrée dans le navigateur, sur votre appareil.

## Contenu

- Examen blanc : 40 questions, 20 secondes chacune, 35 bonnes réponses pour réussir
- 249 questions expliquées, dont 45 sur photo et 20 sur vidéo
- 66 panneaux, avec un catalogue et une recherche
- Fiches de cours et calculateur de distance d'arrêt
- Entraînement par thème et révision des erreurs
- Révision du jour, composée selon vos erreurs et les questions jamais vues
- Lecture des questions à voix haute, si le navigateur dispose d'une voix française
- Résultat par thème après chaque examen blanc
- Objectif quotidien et jours de suite
- Sauvegarde de la progression dans un fichier, à reprendre sur un autre appareil

## Limites

Les questions sont originales : ce ne sont pas celles de l'examen officiel. Elles n'ont pas toutes été vérifiées une par une dans les textes en vigueur. En cas de doute, consultez [Légifrance](https://www.legifrance.gouv.fr) ou une auto-école. Certaines photos et vidéos n'ont pas été prises en France.

## Crédits

Les auteurs et licences des photos et vidéos sont listés dans [CREDITS.md](CREDITS.md).
