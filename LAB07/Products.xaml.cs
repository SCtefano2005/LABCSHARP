using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ENTITY;
using BUSSINES;  // corregí tu "usign" a using

namespace LAB07
{
    public partial class Products : Window
    {
        private BProduct bProduct;  // capa de negocio

        public Products()
        {
            InitializeComponent();
            bProduct = new BProduct();
            LoadProducts();
        }

        // ==============================
        // CREAR PRODUCTO
        // ==============================
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var product = new Product
                {
                    Name = txtName.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    Stock = int.Parse(txtStock.Text)
                };

                bProduct.Create(product);
                MessageBox.Show("Producto creado correctamente ✅");
                LoadProducts();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear producto: " + ex.Message);
            }
        }

        // ==============================
        // LISTAR PRODUCTOS
        // ==============================
        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgProducts.ItemsSource = null;
            dgProducts.ItemsSource = bProduct.Read();
        }

        // ==============================
        // LIMPIAR CAMPOS
        // ==============================
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
        }

        // ==============================
        // ACTUALIZAR PRODUCTO
        // ==============================
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un producto de la lista.");
                    return;
                }

                var product = new Product
                {
                    ProductID = int.Parse(txtId.Text),
                    Name = txtName.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    Stock = int.Parse(txtStock.Text),
                    Active = true
                };

                bProduct.Update(product);
                MessageBox.Show("Producto actualizado correctamente ✏️");
                LoadProducts();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        // ==============================
        // ELIMINAR PRODUCTO
        // ==============================
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un producto de la lista.");
                    return;
                }

                var product = new Product
                {
                    ProductID = int.Parse(txtId.Text)
                };

                bProduct.Delete(product);
                MessageBox.Show("Producto eliminado (soft delete) ❌");
                LoadProducts();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // ==============================
        // CUANDO SELECCIONA UNA FILA DEL GRID
        // ==============================
        private void dgProducts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product product)
            {
                txtId.Text = product.ProductID.ToString();
                txtName.Text = product.Name;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.Stock.ToString();
            }
        }
    }
}
