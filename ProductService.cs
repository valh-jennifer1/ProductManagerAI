using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductManagerAI
{
    /// <summary>
    /// Service de gestion des produits pour l'application ProductManagerAI.
    /// Fournit les opérations CRUD et calculs sur la collection de produits.
    /// </summary>
    public class ProductService
    {
        private readonly List<Product> _products;
        private int _nextId = 1;

        /// <summary>
        /// Initialise une nouvelle instance de la classe ProductService.
        /// </summary>
        public ProductService()
        {
            _products = new List<Product>();
        }

        /// <summary>
        /// Ajoute un nouveau produit à la collection.
        /// </summary>
        /// <param name="product">Le produit à ajouter.</param>
        /// <exception cref="ArgumentNullException">Lancé lorsque product est null.</exception>
        /// <exception cref="ArgumentException">Lancé lorsque le nom du produit est vide ou invalide.</exception>
        public void AddProduct(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Le produit ne peut pas être null.");
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ArgumentException("Le nom du produit ne peut pas être vide.", nameof(product));
            }

            if (product.Price < 0)
            {
                throw new ArgumentException("Le prix du produit ne peut pas être négatif.", nameof(product));
            }

            if (product.Quantity < 0)
            {
                throw new ArgumentException("La quantité du produit ne peut pas être négative.", nameof(product));
            }

            // Assigner un ID automatiquement si non défini
            if (product.Id == 0)
            {
                product.Id = _nextId++;
            }

            _products.Add(product);
        }

        /// <summary>
        /// Récupère la liste complète des produits.
        /// </summary>
        /// <returns>Une liste contenant tous les produits.</returns>
        public List<Product> GetProducts()
        {
            return new List<Product>(_products); // Retourne une copie pour éviter les modifications externes
        }

        /// <summary>
        /// Calcule la valeur totale de tout l'inventaire.
        /// </summary>
        /// <returns>La somme des valeurs de tous les produits en stock.</returns>
        public decimal GetInventoryValue()
        {
            return _products.Sum(product => product.GetTotalValue());
        }

        /// <summary>
        /// Recherche un produit par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du produit à rechercher.</param>
        /// <returns>Le produit trouvé ou null si non trouvé.</returns>
        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        /// <summary>
        /// Obtient le nombre total de produits dans l'inventaire.
        /// </summary>
        /// <returns>Le nombre de produits.</returns>
        public int GetProductCount()
        {
            return _products.Count;
        }
    }
}
