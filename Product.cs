using System;

namespace ProductManagerAI
{
    /// <summary>
    /// Représente un produit dans le système de gestion d'inventaire.
    /// Contient les informations de base d'un produit ainsi que sa quantité en stock.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Obtient ou définit l'identifiant unique du produit.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du produit.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Obtient ou définit le prix unitaire du produit.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Obtient ou définit la quantité de produit en stock.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Calcule la valeur totale du produit en stock.
        /// </summary>
        /// <returns>La valeur totale calculée comme prix × quantité.</returns>
        public decimal GetTotalValue()
        {
            return Price * Quantity;
        }

        /// <summary>
        /// Retourne une représentation textuelle du produit.
        /// </summary>
        /// <returns>Chaîne de caractères décrivant le produit.</returns>
        public override string ToString()
        {
            return $"ID: {Id} | Nom: {Name} | Prix: {Price:C} | Quantité: {Quantity} | Valeur totale: {GetTotalValue():C}";
        }
    }
}
