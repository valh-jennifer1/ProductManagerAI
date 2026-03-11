using System;
using System.Globalization;

namespace ProductManagerAI
{
    class Program
    {
        private static ProductService _productService = new ProductService();

        static void Main(string[] args)
        {
            Console.WriteLine("=== GESTIONNAIRE DE PRODUITS ===");
            Console.WriteLine("Bienvenue dans l'application de gestion de produits !");
            Console.WriteLine();

            bool running = true;
            while (running)
            {
                DisplayMenu();
                Console.Write("Votre choix : ");
                
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine();
                    switch (choice)
                    {
                        case 1:
                            AddProduct();
                            break;
                        case 2:
                            DisplayProducts();
                            break;
                        case 3:
                            DisplayInventoryValue();
                            break;
                        case 4:
                            running = false;
                            Console.WriteLine("Au revoir !");
                            break;
                        default:
                            Console.WriteLine("Choix invalide. Veuillez sélectionner une option entre 1 et 4.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrée invalide. Veuillez entrer un nombre.");
                }
                
                Console.WriteLine();
                Console.WriteLine("Appuyez sur une touche pour continuer...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        /// <summary>
        /// Affiche le menu principal de l'application.
        /// </summary>
        static void DisplayMenu()
        {
            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Ajouter un produit");
            Console.WriteLine("2. Afficher la liste des produits");
            Console.WriteLine("3. Afficher la valeur totale du stock");
            Console.WriteLine("4. Quitter");
            Console.WriteLine();
        }

        /// <summary>
        /// Gère l'ajout d'un nouveau produit.
        /// </summary>
        static void AddProduct()
        {
            Console.WriteLine("=== AJOUT D'UN PRODUIT ===");
            
            try
            {
                Console.Write("Nom du produit : ");
                string name = Console.ReadLine()?.Trim() ?? string.Empty;
                
                Console.Write("Prix unitaire : ");
                if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price))
                {
                    Console.WriteLine("Prix invalide. Veuillez entrer un nombre décimal valide.");
                    return;
                }
                
                Console.Write("Quantité en stock : ");
                if (!int.TryParse(Console.ReadLine(), out int quantity))
                {
                    Console.WriteLine("Quantité invalide. Veuillez entrer un nombre entier valide.");
                    return;
                }

                var product = new Product
                {
                    Name = name,
                    Price = price,
                    Quantity = quantity
                };

                _productService.AddProduct(product);
                Console.WriteLine($"Produit '{name}' ajouté avec succès !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du produit : {ex.Message}");
            }
        }

        /// <summary>
        /// Affiche la liste complète des produits.
        /// </summary>
        static void DisplayProducts()
        {
            Console.WriteLine("=== LISTE DES PRODUITS ===");
            
            var products = _productService.GetProducts();
            
            if (!products.Any())
            {
                Console.WriteLine("Aucun produit dans l'inventaire.");
                return;
            }

            Console.WriteLine($"Nombre de produits : {products.Count}");
            Console.WriteLine();
            
            foreach (var product in products)
            {
                Console.WriteLine(product.ToString());
            }
        }

        /// <summary>
        /// Affiche la valeur totale de l'inventaire.
        /// </summary>
        static void DisplayInventoryValue()
        {
            Console.WriteLine("=== VALEUR TOTALE DU STOCK ===");
            
            decimal totalValue = _productService.GetInventoryValue();
            int productCount = _productService.GetProductCount();
            
            Console.WriteLine($"Nombre de produits : {productCount}");
            Console.WriteLine($"Valeur totale de l'inventaire : {totalValue:C}");
        }
    }
}
