# design_pattern
Show use cases of different design pattern

## Soleil 

Description :
La classe Soleil représente le soleil dans un programme (par exemple une simulation ou un jeu). Elle contient des méthodes comme Briller() qui représentent son comportement.

Pourquoi Singleton ?

Dans notre système, il ne doit exister qu’un seul soleil.

Toutes les parties du programme doivent utiliser le même objet Soleil.

Exemple d’utilisation :

simulation astronomique

moteur de jeu

environnement météo

Si plusieurs objets Soleil existaient, la simulation serait incohérente.

## CacheManager 

Description :
La classe CacheManager gère un cache mémoire qui stocke temporairement des données pour éviter des calculs ou accès répétés (base de données, API, fichiers).

Elle contient par exemple :

une structure de stockage (Dictionary)

des méthodes Add() et Get().

Pourquoi Singleton ?

Toutes les parties de l’application doivent utiliser le même cache.

Si plusieurs caches existaient :

les données seraient dupliquées

certaines classes ne verraient pas les données mises en cache.

Exemple d’utilisation :

cache des résultats de requêtes

cache de configuration

cache d’objets fréquemment utilisés.

## LicenseManager 

Description :
La classe LicenseManager gère la validation et les informations de licence d’un logiciel.

Elle peut :

vérifier une clé

déterminer si la licence est valide

stocker les informations de licence.

Pourquoi Singleton ?

Une application possède une seule licence active.

Toutes les parties du programme doivent vérifier la même licence.

 Exemple réel :

logiciel commercial

logiciel SaaS

activation par clé produit.

Plusieurs instances pourraient provoquer des vérifications incohérentes.

## BoutonRougeNucleaire 

Description :
La classe BoutonRougeNucleaire représente un système de déclenchement critique (symbolique dans l’exemple). Elle possède une méthode comme Appuyer().

Pourquoi Singleton ?

Il ne doit exister qu’un seul point de contrôle.

Cela empêche plusieurs objets capables de déclencher l’action critique.

Cas similaires réels :

arrêt d’urgence industriel

système de shutdown global

bouton d’arrêt serveur.

Plusieurs boutons pourraient créer des conflits de contrôle.

## Logger 

Description :
La classe Logger sert à enregistrer les événements et erreurs de l’application.

Elle peut écrire :

dans un fichier

dans la console

dans une base de données.

Pourquoi Singleton ?

Toutes les classes doivent écrire dans le même système de logs.

Cela garantit :

un historique centralisé

un ordre cohérent des événements.

Exemple réel :

journal d’erreurs

suivi d’exécution

audit système.

➡️ Plusieurs loggers pourraient produire des journaux dispersés ou incohérents.
