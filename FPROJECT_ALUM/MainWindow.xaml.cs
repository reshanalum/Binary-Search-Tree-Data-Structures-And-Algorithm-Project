using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FPROJECT_DSA_ALUM.Models;
using PROJECT_DSA_ALUM.Models;

namespace FPROJECT_ALUM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;
            _binaryTreeInt = new BinaryTree<int>();
            _binaryTreeString = new BinaryTree<string>();

            GapSlider.ValueChanged += GapSlider_ValueChanged; // Slider for node gpap
            MainCanvas.RenderTransform = scaleTransform; // Slider for zooming


            Loaded += MainWindow_Loaded;
        }

        private BinaryTree<int> _binaryTreeInt;
        private BinaryTree<string> _binaryTreeString;
        private ScaleTransform scaleTransform = new ScaleTransform(1, 1);
        private double gap = 20; // gaps in order for nodes to not overlap;


        private string _output;

        public string Output
        {
            get => _output;
            set
            {
                _output = value;
                OnPropertyChanged();
            }

        }

        private int? _highlightIntNodeValue;

        public int? HighlightIntNodeValue
        {
            get => _highlightIntNodeValue;
            set
            {
                _highlightIntNodeValue = value;
                UpdateTreeVisualization(); // Trigger a redraw of the tree when the value changes
            }
        }

        private string? _highlightStringNodeValue;

        public string? HighlightStringNodeValue
        {
            get => _highlightStringNodeValue;
            set
            {
                _highlightStringNodeValue = value;
                UpdateTreeVisualization(); // Trigger a redraw of the tree when the value changes
            }
        }

        //Sliders

        private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Update the scale transform based on the slider value
            scaleTransform.ScaleX = e.NewValue;
            scaleTransform.ScaleY = e.NewValue;
        }
        private void GapSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            gap = e.NewValue; // Update the gap based on the slider's value
            UpdateTreeVisualization(); // Redraw the tree with the new gap
        }



        // Placement of the tree in the visible part of the canvas
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CenterCanvasInScrollViewer(); // Will be called in the Mainwindow :) 
        }

        private void CenterCanvasInScrollViewer()
        {
            MainScrollViewer.UpdateLayout(); // Update the layout
            double canvasCenterX = MainCanvas.ActualWidth / 2;
            double scrollViewerCenterX = MainScrollViewer.ViewportWidth / 2;
            double horizontalOffset = canvasCenterX - scrollViewerCenterX;

            MainScrollViewer.ScrollToHorizontalOffset(horizontalOffset);
            MainScrollViewer.ScrollToTop();
        }


        //Buttons
        private void InsertButton_Click(object sender, RoutedEventArgs e)
        {
            IEnumerable<int> intTraversal = _binaryTreeInt.BreadthFirstTraversal();
            IEnumerable<string> stringTraversal = _binaryTreeString.BreadthFirstTraversal();
            IEnumerable<object> mainTraversal = Enumerable.Empty<object>(); // An empty collection
            var arrayOfNodes = Input.Text.Split(',');

            // Determine which traversal to use based on the checkbox
            if (IntCheckBox.IsChecked == true)
            {
                mainTraversal = intTraversal.Cast<object>();
                StringCheckBox.IsEnabled = false;
                IntCheckBox.IsEnabled = false;
            }
            else if (StringCheckBox.IsChecked == true)
            {
                mainTraversal = stringTraversal.Cast<object>();
                StringCheckBox.IsEnabled = false;
                IntCheckBox.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("Please check the box of the type of tree to be constructed.");
                return;
            }

            // Check to see if the node inserted is unique
            foreach (var node in mainTraversal)
            {
                if (Convert.ToString(node) == Input.Text)
                {
                    string message =
                        $"The value inputted, [{Input.Text}] already exists in the Binary Search Tree. Please insert another value.";
                    string caption = "Information";
                    MessageBoxButton button = MessageBoxButton.OK;
                    MessageBoxImage icon = MessageBoxImage.Error;
                    MessageBox.Show(message, caption, button, icon);
                    return;
                }
            }

            if (string.IsNullOrEmpty(Input.Text))
            {
                MessageBox.Show("Please enter a valid value.");
                return;
            }

            // Insert into the integer tree if the checkbox is checked for integers
            if (IntCheckBox.IsChecked == true)
            {
                foreach (var ch in arrayOfNodes[0]) //Makes sure that the Input is a digit
                {
                    if (!Char.IsDigit(ch))
                    {
                        MessageBox.Show("Please enter an integer.");
                        Input.Clear();
                        return;
                    }
                }

                foreach (var node in arrayOfNodes) _binaryTreeInt.Insert(Convert.ToInt32(node));
            }
            else // Insert into the string tree if the checkbox is checked for strings
            {
                foreach (var ch in arrayOfNodes[0])
                {
                    if (Char.IsDigit(ch)) //Makes sure that the Input is a string
                    {
                        MessageBox.Show("Please enter a string.");
                        Input.Clear();
                        return;
                    }
                }

                foreach (var node in arrayOfNodes) _binaryTreeString.Insert(node);
            }

            UpdateTreeVisualization(); // Update tree visualization with new gap and positions
            ClearHighlights();
            Input.Clear();
            NumOfNodes.Clear();
            Output = string.Empty;
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            IEnumerable<int> intTraversal;
            IEnumerable<string> stringTraversal;
            var foundNode = 0;

            if (string.IsNullOrWhiteSpace(Input.Text))
            {
                string message = $"A value has not been inputted. Please try again.";
                string caption = "Information";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Error;
                MessageBox.Show(message, caption, button, icon);
                return;
            }

            if (IntCheckBox.IsChecked == true)
            {
                intTraversal = _binaryTreeInt.BreadthFirstTraversal();
                foreach (var node in intTraversal)
                {
                    if (Convert.ToString(node) == Input.Text) foundNode++;
                }
            }
            else if (StringCheckBox.IsChecked == true)
            {
                stringTraversal = _binaryTreeString.BreadthFirstTraversal();
                foreach (var node in stringTraversal)
                {
                    if (Convert.ToString(node) == Input.Text) foundNode++;
                }
            }

            if (foundNode != 1)
            {
                string message = $"A node with the value {Input.Text} does not exists in the Binary Search Tree.";
                string caption = "Information";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Error;
                MessageBox.Show(message, caption, button, icon);
                return;
            }
            else if (IntCheckBox.IsChecked == true)
                _binaryTreeInt.Delete(Convert.ToInt32(Input.Text), BinaryTreeDeleteOptions.ByCopying);
            else _binaryTreeString.Delete(Input.Text, BinaryTreeDeleteOptions.ByCopying);

            UpdateTreeVisualization();
            ClearHighlights();
            Input.Clear();
            NumOfNodes.Clear();
            Output = string.Empty;

        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            IEnumerable<int> intTraversal;
            IEnumerable<string> stringTraversal;

            Output = string.Empty; // Clear previous output
            string result = string.Empty;

            if (PrintComboBox.SelectedItem == null) // Check if a traversal type is selected
            {
                string message = $"Please select the type of traversal requested.";
                string caption = "Information";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Error;
                MessageBox.Show(message, caption, button, icon);
                return;
            }

            // Get the selected traversal type
            string selectedTraversal = (PrintComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (IntCheckBox.IsChecked == true)
            {
                if (selectedTraversal == "Breadth First") intTraversal = _binaryTreeInt.BreadthFirstTraversal();
                else if (selectedTraversal == "Pre-Order") intTraversal = _binaryTreeInt.PreOrderTraveral();
                else if (selectedTraversal == "In-Order") intTraversal = _binaryTreeInt.InOrderTraveral();
                else intTraversal = _binaryTreeInt.PostOrderTraveral();

                foreach (var node in intTraversal) result += $"{node}, ";

                if (result.Length > 0) result = result.Substring(0, result.Length - 2); // Remove last comma and space
            }

            if (StringCheckBox.IsChecked == true)
            {
                if (selectedTraversal == "Breadth First") stringTraversal = _binaryTreeString.BreadthFirstTraversal();
                else if (selectedTraversal == "Pre-Order") stringTraversal = _binaryTreeString.PreOrderTraveral();
                else if (selectedTraversal == "In-Order") stringTraversal = _binaryTreeString.InOrderTraveral();
                else stringTraversal = _binaryTreeString.PostOrderTraveral();

                foreach (var node in stringTraversal) result += $"{node}, ";

                if (result.Length > 0) result = result.Substring(0, result.Length - 2); // Remove last comma and space
            }

            Output = result; // Set the output to the result of the traversal

            ClearHighlights();
            NumOfNodes.Clear();
            Input.Clear();
        }


        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            string message = $"Are you sure that you want to clear the Binary Tree.";
            string caption = "Information";

            MessageBoxButton button = MessageBoxButton.OKCancel;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result = MessageBox.Show(message, caption, button, icon);

            if (result == MessageBoxResult.OK)
            {
                var intTraversal = _binaryTreeInt.BreadthFirstTraversal();
                var stringTraversal = _binaryTreeString.BreadthFirstTraversal();

                if (IntCheckBox.IsChecked == true)
                {
                    foreach (var node in intTraversal) _binaryTreeInt.Delete(node);
                    IntCheckBox.IsChecked = false;
                    StringCheckBox.IsEnabled = true;
                    IntCheckBox.IsEnabled = true;
                }
                else
                {
                    foreach (var node in stringTraversal) _binaryTreeString.Delete(node);
                    StringCheckBox.IsChecked = false;
                    StringCheckBox.IsEnabled = true;
                    IntCheckBox.IsEnabled = true;
                }

            }

            UpdateTreeVisualization();
            CenterCanvasInScrollViewer();
            Input.Clear();
            NumOfNodes.Clear();
            Output = string.Empty;

        }

        private void BalanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (IntCheckBox.IsChecked == true) _binaryTreeInt.BalanceTree();
            else _binaryTreeString.BalanceTree();
            ClearHighlights();
            UpdateTreeVisualization();


        }


        private void AutoGenButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumOfNodes.Text) ||
                (IntCheckBox.IsChecked == false && StringCheckBox.IsChecked == false))
            {
                string message = $"A value has not been inputted or the value type of the tree has not been indicated. Please try again.";
                string caption = "Information";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Error;
                MessageBox.Show(message, caption, button, icon);
                return;
            }

            var numNodes = Convert.ToInt32(NumOfNodes.Text);
            Random random = new Random();

            if (IntCheckBox.IsChecked == true)
            {
                StringCheckBox.IsEnabled = false;
                var traversal = _binaryTreeInt.BreadthFirstTraversal();
                foreach (int node in traversal)
                    _binaryTreeInt.Delete(node); //Delete an existing binary tree in the canvas

                // makes sure that all values of the nodes are distinct
                var valueNode = 0;
                var valueList = new List<int>();
                for (int i = 0; i < numNodes; i++)
                {
                    valueNode = random.Next(0, 10000);
                    while (valueList.Contains(valueNode)) valueNode = random.Next(0, 1000); //To avoid redundant values
                    valueList.Add(valueNode);
                }

                foreach (var numNode in valueList) _binaryTreeInt.Insert(numNode);
            }
            else if (StringCheckBox.IsChecked == true)
            {
                IntCheckBox.IsEnabled = false;
                var traversal = _binaryTreeInt.BreadthFirstTraversal(); //Delete an existing binary tree in the canvas
                foreach (int node in traversal) _binaryTreeInt.Delete(node);

                var stringList = new List<string>();
                string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

                for (int i = 0; i < numNodes; i++)
                {
                    var stringNode = string.Empty;
                    for (int j = 0; j < 5; j++) //Will generate string with 5 characters
                    {
                        int index = random.Next(characters.Length); // Get random index from characters string
                        stringNode += characters[index];
                    }

                    while (stringList.Contains(stringNode)) //To avoid redundant strings
                    {
                        stringNode = string.Empty;
                        for (int j = 0; j < 5; j++)
                        {
                            int index = random.Next(characters.Length);
                            stringNode += characters[index];
                        }
                    }

                    stringList.Add(stringNode);
                }

                foreach (var numNode in stringList) _binaryTreeString.Insert(numNode);
            }

            ClearHighlights();
            UpdateTreeVisualization();
            CenterCanvasInScrollViewer();
            NumOfNodes.Clear();
            Input.Clear();
            Output = string.Empty;

        }

        private void FindButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(Input.Text, out int value)) // If it's an integer value
            {
                var node = FindNodeByValue(_binaryTreeInt.Root, value); // Find the node in the int binary tree
                if (node != null) HighlightIntNodeValue = value; // Update the value to highlight
                else
                {
                    MessageBox.Show("Node not found.");
                    return;
                }
            }
            else if (!string.IsNullOrEmpty(Input.Text)) // If it's a string value
            {
                var node = FindNodeByValue(_binaryTreeString.Root,
                    Input.Text); // Find the node in the string binary tree
                if (node != null) HighlightStringNodeValue = Input.Text; // Update the value to highlight
                else
                {
                    MessageBox.Show("Node not found.");
                    return;

                }
            }
            else
            {
                MessageBox.Show("Invalid input.");
                return;
            }

            // Clear the input after the operation
            Input.Clear();
            NumOfNodes.Clear();
        }

        // Methods in finding a node

        private BinaryTreeNode<string> FindNodeByValue(BinaryTreeNode<string> node, string value) // For String
        {
            if (node == null) return null; // Node is not found.
            if (node.Data == value) return node; // Found the node with the given value.

            // If the value is smaller than the current node's value, search in the left subtree.
            if (string.Compare(value, node.Data) < 0) return FindNodeByValue(node.Left, value);

            // If the value is larger than the current node's value, search in the right subtree.
            return FindNodeByValue(node.Right, value);
        }

        private BinaryTreeNode<int> FindNodeByValue(BinaryTreeNode<int> node, int value) // For int
        {
            if (node == null) return null; // Node is not found.
            if (node.Data == value) return node; // Found the node with the given value.

            // If the value is smaller than the current node's value, search in the left subtree.
            if (value < node.Data) return FindNodeByValue(node.Left, value);
            // If the value is larger than the current node's value, search in the right subtree.
            return FindNodeByValue(node.Right, value);
        }

        public void ClearHighlights()
        {
            HighlightIntNodeValue = null;
            HighlightStringNodeValue = null;
        }

        //Methods for tree visualization
        public void UpdateTreeVisualization()
        {
            MainCanvas.Children.Clear(); // Clear existing tree visualization

            double centerX = MainCanvas.Width / 2; // Calculate center X position of the visible area
            double startY = 30; // Starting Y position

            if (_binaryTreeInt?.Root != null)
            {
                DrawTree(_binaryTreeInt.Root, centerX, startY, MainCanvas.ActualWidth / 4, 40, true,
                    _binaryTreeInt.Root);
            }
            else if (_binaryTreeString?.Root != null)
            {
                DrawTree(_binaryTreeString.Root, centerX, startY, MainCanvas.ActualWidth / 4, 40, true,
                    _binaryTreeString.Root);
            }

        }

        private void DrawLine(double xFrom, double yFrom, double xTo, double yTo)
        {
            // Only draw line if there is a child node (either left or right)
            if (xFrom != xTo || yFrom != yTo) // This ensures no line is drawn if there is no child node
            {
                var line = new Line
                {
                    X1 = xFrom,
                    X2 = xTo,
                    Y1 = yFrom,
                    Y2 = yTo,
                    Stroke = Brushes.LightSeaGreen,
                    StrokeThickness = 3
                };
                MainCanvas.Children.Add(line);
            }
        }

        private void DrawImageAsNode<T>(BinaryTreeNode<T> node, double x, double y, bool isRoot)
        {
            var image = new Image();
            if (node.Equals(_binaryTreeString.Root) || node.Equals(_binaryTreeInt.Root))
            {
                image.Width = 110;
                image.Height = 110;
                if (node.Data.Equals(HighlightIntNodeValue) || node.Data.Equals(HighlightStringNodeValue))
                {
                    // Image of the node will be changed if the find button is clicked.
                    image.Source = new BitmapImage(new Uri(@"Images/HighlightedRoot.png", UriKind.Relative));
                }
                else
                {
                    image.Source = new BitmapImage(new Uri(@"Images/Root.png", UriKind.Relative));
                }
            }
            else
            {
                image.Width = 80;
                image.Height = 80;
                if (node.Data.Equals(HighlightIntNodeValue) || node.Data.Equals(HighlightStringNodeValue))
                {
                    // Change the image for the found node (highlighted)
                    image.Source = new BitmapImage(new Uri(@"Images/HighlightedLeaf.png", UriKind.Relative));
                }
                else
                {
                    image.Source = new BitmapImage(new Uri(@"Images/leaf.png", UriKind.Relative));
                }
            }

            // Adjust the positioning of the image to be centered
            Canvas.SetLeft(image, x - image.Width / 2);
            Canvas.SetTop(image, y - image.Height / 2);
            MainCanvas.Children.Add(image);

            // Draw the node value above the image
            var text = new TextBlock
            {
                Text = node.Data.ToString(),
                Foreground = Brushes.DarkSlateBlue,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // Position the text above the image
            Canvas.SetLeft(text, x);
            if (node.Equals(_binaryTreeString.Root) || node.Equals(_binaryTreeInt.Root)) Canvas.SetTop(text, y - 50);
            else Canvas.SetTop(text, y - 35);

            MainCanvas.Children.Add(text);
        }


        private void DrawTree<T>(BinaryTreeNode<T> node, double startX, double startY, double availableWidth,
            double verticalDistance, bool isRoot, BinaryTreeNode<T> rootNode)
        {
            if (node == null) return;

            double leftWidth = GetTreeWidth(node.Left, availableWidth / 2);
            double rightWidth = GetTreeWidth(node.Right, availableWidth / 2);
            double totalWidth = leftWidth + rightWidth + gap;

            // Draws the left subtree
            if (node.Left != null)
            {
                double leftX = startX - (totalWidth / 2) + (leftWidth / 2); // Center the left child
                double leftY = startY + 50; // Set Y position to be 50 units below the parent
                DrawLine(startX, startY, leftX, leftY); // Draw line to left child

                // Recursively draw the left subtree
                DrawTree(node.Left, leftX, leftY, leftWidth, verticalDistance, false, rootNode);
            }

            // Draw the right subtree 
            if (node.Right != null)
            {
                double rightX = startX + (totalWidth / 2) - (rightWidth / 2); // Center the right child
                double rightY = startY + 50; // Set Y position to be 50 units below the parent
                DrawLine(startX, startY, rightX, rightY); // Draw line to right child

                // Recursively draw the right subtree
                DrawTree(node.Right, rightX, rightY, rightWidth, verticalDistance, false, rootNode);
            }

            // Draw the current node :)
            DrawImageAsNode(node, startX, startY, isRoot);
        }

        private double GetTreeWidth<T>(BinaryTreeNode<T> node, double availableWidth)
        {
            if (node == null)
                return 0;

            // Calculate the width of left and right subtrees
            double leftWidth = GetTreeWidth(node.Left, availableWidth / 2);
            double rightWidth = GetTreeWidth(node.Right, availableWidth / 2);

            return leftWidth + rightWidth + gap;
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


    }



}