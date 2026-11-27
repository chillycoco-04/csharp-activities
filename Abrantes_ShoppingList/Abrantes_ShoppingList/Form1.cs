using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Abrantes_ShoppingList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void RefreshListBox()
        {
            listBox1.Items.Clear();

            string selectedCategory = typeBox.Text.Trim();

            // Search matching category
            foreach (TreeNode parent in wholeTree.Nodes)
            {
                if (parent.Text.Equals(selectedCategory,
                    StringComparison.OrdinalIgnoreCase))
                {
                    // Load only that category's children
                    foreach (TreeNode child in parent.Nodes)
                    {
                        listBox1.Items.Add(child.Text);
                    }

                    break;
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            
            string item = itemBox.Text.Trim();

            // Prevent empty input
            if (string.IsNullOrWhiteSpace(item))
            {
                MessageBox.Show("Enter an item to delete.");
                return;
            }

            bool found = false;

            // Search all categories
            foreach (TreeNode parent in wholeTree.Nodes)
            {
                // Search child items
                foreach (TreeNode child in parent.Nodes)
                {
                    // Ignore uppercase/lowercase differences
                    if (child.Text.Equals(item, StringComparison.OrdinalIgnoreCase))
                    {
                        parent.Nodes.Remove(child);

                        found = true;

                        MessageBox.Show("Item deleted.");
                        break;
                    }
                }

                if (found)
                {
                    break;
                }
            }

            // If item not found
            if (!found)
            {
                MessageBox.Show("Item not found.");
            }
            RefreshListBox();
            itemBox.Clear();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            
            string category = typeBox.Text.Trim();
            string item = itemBox.Text.Trim();

            // Prevent empty values
            if (string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(item))
            {
                MessageBox.Show("Please enter values.");
                return;
            }

            TreeNode categoryNode = null;

            // Find category
            foreach (TreeNode node in wholeTree.Nodes)
            {
                if (node.Text.ToUpper() == category.ToUpper())
                {
                    categoryNode = node;
                    break;
                }
            }

            // Create category if missing
            if (categoryNode == null)
            {
                categoryNode = new TreeNode(category);
                wholeTree.Nodes.Add(categoryNode);
            }

            // Check duplicates across ALL child nodes
            bool exists = false;

            foreach (TreeNode parent in wholeTree.Nodes)
            {
                foreach (TreeNode child in parent.Nodes)
                {
                    if (child.Text.ToUpper() == item.ToUpper())
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    break;
                }
            }

            // Add item if unique
            if (!exists)
            {
                categoryNode.Nodes.Add(item);
                categoryNode.Expand();
            }
            else
            {
                MessageBox.Show("Item already exists.");
            }
            RefreshListBox();
            itemBox.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void typeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshListBox();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            wholeTree.Nodes.Clear();

            listBox1.Items.Clear();

            MessageBox.Show("List Cleared.");
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchItem = searchItemBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchItem))
            {
                MessageBox.Show("Enter item to search.");
                return;
            }

            bool found = false;

            foreach (TreeNode parent in wholeTree.Nodes)
            {
                foreach (TreeNode child in parent.Nodes)
                {
                    if (child.Text.Equals(searchItem,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        // Change category automatically
                        typeBox.Text = parent.Text;

                        // Refresh ListBox
                        RefreshListBox();

                        // Expand parent
                        parent.Expand();

                        // Highlight TreeView item
                        wholeTree.SelectedNode = child;
                        child.EnsureVisible();
                        wholeTree.Focus();

                        // Highlight ListBox item
                        listBox1.SelectedItem = child.Text;

                        found = true;

                        break;
                    }
                }

                if (found)
                {
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("Item not found.");
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter = "Text Files|*.txt";
            saveFileDialog1.Title = "Save Shopping List";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer =
                    new StreamWriter(saveFileDialog1.FileName))
                {
                    foreach (TreeNode parent in wholeTree.Nodes)
                    {
                        // Write category
                        writer.WriteLine(parent.Text);

                        // Write child items
                        foreach (TreeNode child in parent.Nodes)
                        {
                            writer.WriteLine("    " + child.Text);
                        }

                        // Blank line between categories
                        writer.WriteLine();
                    }
                }

                MessageBox.Show("List saved successfully.");
            }
        }
    }
    
}
