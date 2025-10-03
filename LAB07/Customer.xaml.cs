using System;
using System.Collections.Generic;
using System.Windows;
using ENTITY;
using BUSSINES;

namespace LAB07
{
    public partial class Customer : Window
    {
        private BCustomer bCustomer;

        public Customer()
        {
            InitializeComponent();
            bCustomer = new BCustomer();
            LoadCustomers();
        }


        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var customer = new ENTITY.Customer
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text
                };

                bCustomer.Create(customer);
                MessageBox.Show("Cliente creado correctamente ✅");
                LoadCustomers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear cliente: " + ex.Message);
            }
        }


        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un cliente de la lista.");
                    return;
                }

                var customer = new ENTITY.Customer
                {
                    CustomerID = int.Parse(txtId.Text),
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text,
                    Active = true
                };

                bCustomer.Update(customer);
                MessageBox.Show("Cliente actualizado correctamente ✏️");
                LoadCustomers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }


        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un cliente de la lista.");
                    return;
                }

                var customer = new ENTITY.Customer
                {
                    CustomerID = int.Parse(txtId.Text)
                };

                bCustomer.Delete(customer);
                MessageBox.Show("Cliente eliminado (soft delete) ❌");
                LoadCustomers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }


        private void btnList_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            dgCustomers.ItemsSource = null;
            dgCustomers.ItemsSource = bCustomer.Read();
        }


        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
        }

        private void dgCustomers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgCustomers.SelectedItem is ENTITY.Customer customer)
            {
                txtId.Text = customer.CustomerID.ToString();
                txtName.Text = customer.Name;
                txtAddress.Text = customer.Address;
                txtPhone.Text = customer.Phone;
            }
        }
    }
}

