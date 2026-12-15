# Gestion de bibliothèque (ASP.NET Web Forms)

Application web de gestion de livres développée en C# avec ASP.NET Web Forms et une base de données SQL Server. Projet réalisé au Collège LaSalle dans le cadre d'une évaluation de mi-session.

## Fonctionnalités

- Afficher la liste des livres.
- Ajouter un livre (titre, auteur, catégorie, prix).
- Modifier un livre existant.
- Supprimer un livre, après l'affichage de ses informations.

## Technologies

- C#
- ASP.NET Web Forms (.NET Framework 4.8)
- SQL Server LocalDB
- ADO.NET avec requêtes paramétrées
- Page maître (Site.Master) partagée par toutes les pages

## Structure du projet

- Default.aspx : page d'accueil
- ViewBooks.aspx : liste des livres
- AddBook.aspx : ajout d'un livre
- EditBook.aspx : modification d'un livre
- DeleteBook.aspx : suppression d'un livre

## Lancer le projet

1. Ouvrir Midterm_03241_WebForms.sln dans Visual Studio.
2. Créer une base de données LocalDB nommée ExamDB (le fichier de base de données n'est pas inclus dans le dépôt) avec une table Books contenant les colonnes Id, Title, Author, Category et Price.
3. Vérifier la chaîne de connexion dans Web.config, puis lancer le projet avec F5.

## Auteur

Wilfried Tamba Soh, étudiant en développement web au Collège LaSalle.
