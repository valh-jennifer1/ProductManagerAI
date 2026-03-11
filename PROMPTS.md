# PROMPTS UTILISÉS POUR LE PROJET PRODUCTMANAGERAI

## PROMPT 1 - CRÉATION DE LA CLASSE PRODUCT

**Contexte :** Je développe une application console .NET pour la gestion de produits. J'ai besoin d'un modèle métier représentant un produit.

**Consigne :** Crée une classe Product en C# avec les propriétés suivantes :
- Id (entier)
- Name (chaîne de caractères) 
- Price (décimal)
- Quantity (entier)

**Contraintes :**
- Ajoute la documentation XML automatique pour chaque propriété et méthode
- Crée une méthode GetTotalValue() qui retourne Price * Quantity
- Le code doit être propre et suivre les conventions C#
- Ajoute des validations basiques si nécessaire

**Résultat attendu :** Une classe Product complète avec documentation XML et méthode de calcul.

---

## PROMPT 2 - CRÉATION DU SERVICE MÉTIER

**Contexte :** J'ai une classe Product et j'ai besoin d'un service pour gérer la collection de produits dans mon application.

**Consigne :** Crée une classe ProductService avec les méthodes suivantes :
- AddProduct(Product product) pour ajouter un produit
- List<Product> GetProducts() pour récupérer tous les produits
- decimal GetInventoryValue() pour calculer la valeur totale du stock

**Contraintes :**
- Utilise une List<Product> interne pour stocker les produits
- Gère les cas d'erreurs (produit null, etc.)
- Ajoute la documentation XML
- Le code doit être testable et suivre les principes SOLID

**Résultat attendu :** Un service métier fonctionnel avec gestion des erreurs et documentation.

---

## PROMPT 3 - CRÉATION DE L'INTERFACE CONSOLE

**Contexte :** J'ai les classes Product et ProductService, je dois créer une interface utilisateur console interactive.

**Consigne :** Modifie le Program.cs pour créer un menu interactif avec les options suivantes :
1. Ajouter un produit
2. Afficher la liste des produits
3. Afficher la valeur totale du stock
4. Quitter

**Contraintes :**
- Utilise une boucle pour le menu
- Valide les entrées utilisateur
- Affiche des messages clairs et informatifs
- Gère les erreurs de saisie
- Le code doit être lisible et bien structuré

**Résultat attendu :** Une application console fonctionnelle avec menu interactif et gestion des entrées utilisateur.

---

## PROMPT 4 - CRÉATION DES TESTS UNITAIRES

**Contexte :** Je dois tester la méthode GetTotalValue() de ma classe Product pour m'assurer qu'elle fonctionne correctement.

**Consigne :** Crée un projet de tests unitaires MSTest et écris 2 tests pour la méthode GetTotalValue() :
- Un test normal avec prix et quantité positifs
- Un test limite avec quantité à zéro ou prix négatif

**Contraintes :**
- Utilise MSTest comme framework de test
- Nomme les tests de manière descriptive
- Utilise les assertions appropriées
- Teste les cas nominaux et les cas limites

**Résultat attendu :** Deux tests unitaires passants qui valident le comportement de GetTotalValue().
