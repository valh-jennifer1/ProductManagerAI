# ProductManagerAI

Application console de gestion de produits développée avec l'aide de l'IA dans le cadre d'un examen de codage en paire.

## Description

ProductManagerAI est une mini-application qui permet de :
- Ajouter des produits à un inventaire
- Afficher la liste des produits
- Calculer la valeur totale du stock

## Structure du projet

```
/src
├── Program.cs           # Interface console et menu interactif
├── Product.cs           # Modèle métier Produit
├── ProductService.cs    # Service de gestion des produits
/tests
├── ProductTests.cs      # Tests unitaires MSTest
├── ProductManagerAI.Tests.csproj
PROMPTS.md               # Prompts utilisés pour la génération IA
README.md                # Documentation du projet
```

## Fonctionnalités

### 1. Ajout de produit
- Saisie du nom, prix et quantité
- Validation des entrées utilisateur
- Gestion des erreurs

### 2. Affichage des produits
- Liste complète avec formatage
- Affichage des détails individuels
- Compteur de produits

### 3. Calcul de la valeur d'inventaire
- Somme automatique des valeurs
- Affichage formaté en devise
- Statistiques globales

## Analyse du code IA

### Quelle partie du code a été générée par l'IA ?

L'IA a généré la majorité du code de base :
- **Classe Product** : Structure complète avec documentation XML et méthode GetTotalValue()
- **Classe ProductService** : Implémentation complète des méthodes CRUD et calculs
- **Interface console (Program.cs)** : Menu interactif avec gestion des entrées utilisateur
- **Tests unitaires** : 4 tests complets avec différents cas de figure

### Quelle erreur avez-vous corrigée ?

**Erreurs identifiées dans les prompts du sujet :**

1. **Prompt 1 (Classe Product) - Manque de spécifications de validation :**
   - **Erreur** : Le prompt ne spécifiait pas de validations pour les valeurs négatives
   - **Correction** : Ajout de validations dans ProductService pour prix et quantité négatifs

2. **Prompt 3 (Interface console) - Gestion des entrées utilisateur incomplète :**
   - **Erreur** : Le prompt demandait un menu mais ne spécifiait pas comment gérer les erreurs de saisie
   - **Correction** : Implémentation complète avec TryParse, messages d'erreur et boucle de validation

3. **Prompt 4 (Tests) - Spécification minimale :**
   - **Erreur** : Le prompt ne demandait que 2 tests mais ne couvrait pas tous les cas importants
   - **Correction** : Ajout de 4 tests complets incluant précision décimale et cas edge

**Corrections techniques apportées :**

```csharp
// Erreur initiale (code IA basique) :
decimal price = decimal.Parse(Console.ReadLine()); // Lance une exception si invalide

// Correction apportée :
if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price))
{
    Console.WriteLine("Prix invalide. Veuillez entrer un nombre décimal valide.");
    return;
}
```

```csharp
// Erreur dans ProductService (pas de validation) :
public void AddProduct(Product product) {
    _products.Add(product); // Ajout même si prix négatif
}

// Correction avec validation complète :
if (product.Price < 0) {
    throw new ArgumentException("Le prix du produit ne peut pas être négatif.");
}
```

**Amélioration de la robustesse :**
- Gestion des entrées utilisateur avec TryParse
- Validation des données métier (prix/quantité positifs)
- Messages d'erreur clairs et informatifs
- Protection contre les exceptions non gérées

### Comment avez-vous amélioré le prompt ?

**Amélioration 1 - Ajout de contraintes spécifiques :**
- Spécification explicite de la gestion des erreurs
- Exigence de validation des entrées utilisateur
- Demandes de messages clairs et informatifs

**Amélioration 2 - Contexte enrichi :**
- Description précise du scénario d'utilisation
- Spécification des cas limites à gérer
- Exigences de formatage et d'UX

**Amélioration 3 - Résultats attendus détaillés :**
- Structure exacte du menu attendu
- Comportement spécifique en cas d'erreur
- Formatage des sorties (devise, etc.)

**Exemple d'amélioration de prompt :**
```
**Contraintes :**
- Utilise une boucle pour le menu
- Valide les entrées utilisateur avec TryParse
- Affiche des messages clairs et informatifs
- Gère les erreurs de saisie
- Ajoute des pauses entre les opérations
```

## Technologies utilisées

- **.NET 9** - Framework cible
- **C#** - Langage de programmation
- **MSTest** - Framework de tests unitaires
- **Console Application** - Type d'application

## Lancement de l'application

```bash
# Compiler et exécuter
dotnet run --project ProductManagerAI

# Exécuter les tests
dotnet test ProductManagerAI.Tests
```

## Tests

Les tests unitaires couvrent :
- Cas nominal : prix et quantité positifs
- Cas limite : quantité à zéro
- Cas edge : prix négatif
- Précision : valeurs décimales complexes

Résultat : **5/5 tests réussis** ✅

## Bonus potentiel

Pour aller plus loin, on pourrait ajouter :
- Sauvegarde JSON des produits
- Refactoring Clean Code
- Interface graphique
- Base de données
- Authentification

---

**Développé avec ❤️ et l'aide de l'IA**
