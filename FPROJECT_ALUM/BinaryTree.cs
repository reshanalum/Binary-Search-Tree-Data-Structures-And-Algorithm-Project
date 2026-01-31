using FPROJECT_ALUM;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FPROJECT_DSA_ALUM.Models;

namespace PROJECT_DSA_ALUM.Models
{
    public enum BinaryTreeDeleteOptions
    {
        ByMerging, ByCopying
    }
    public class BinaryTree<T> 
    {
        public BinaryTreeNode<T> Root { get; set; }
        public int Count { get; private set; }

        public BinaryTreeNode<T> Delete(T dataToDelete,
                                   BinaryTreeDeleteOptions deleteOptions
                                       = BinaryTreeDeleteOptions.ByCopying)
        {
            // look for the node to delete
            var current = Root;
            BinaryTreeNode<T> parent = null;

            while (current != null)
            {
                int compareResult = Comparer<T>.Default.Compare(dataToDelete, current.Data);
                if (compareResult == 0) break; // this means that the node has been found
                parent = current;
                if (compareResult < 0) current = current.Left;
                else if (compareResult > 0) current = current.Right;

                if (current == null) throw new InvalidOperationException("Data does not exists in the binary tree.");
            }

            // create a copy of the node to be deleted to avoid modifications of its
            // left and right subtree (thus destroying the binary tree)
            var deleted = new BinaryTreeNode<T>(current.Data);

            // get children count of the node to delete.
            int childrenCount = GetChildrenCount(current);

            // node is a leaf
            if (childrenCount == 0)
            {
                if (current == Root)
                {
                    Root = null;
                }
                else
                {
                    bool isLeft = IsLeftChild(parent, current);
                    if (isLeft) parent.Left = null;
                    else parent.Right = null;
                }
            }
            // node has one child
            else if (childrenCount == 1)
            {
                if (current == Root)
                {
                    // check which child will become the root.
                    if (Root.Left != null) Root = Root.Left;
                    else Root = Root.Right;
                }
                else
                {
                    bool isLeft = IsLeftChild(parent, current);
                    if (isLeft)
                    {
                        // determine which child of the node to delete
                        // should be set to the parent
                        if (current.Left != null) parent.Left = current.Left;
                        else parent.Left = current.Right;
                    }
                    else
                    {
                        if (current.Left != null) parent.Right = current.Left;
                        else parent.Right = current.Right;
                    }
                }
            }
            // node has two children
            else
            {
                return DeleteNodeWithTwoChildren(parent, current, deleteOptions);
            }

            return deleted;
        }

        internal BinaryTreeNode<T> DeleteNodeWithTwoChildren(BinaryTreeNode<T>? parent, BinaryTreeNode<T> current, BinaryTreeDeleteOptions deleteOptions)
        {
            var deleted = new BinaryTreeNode<T>(current.Data);
            if (deleteOptions == BinaryTreeDeleteOptions.ByMerging)
            {
                // go to the left subtree
                var temp = current.Left;
                // go to the rightmost node
                while (temp != null)
                    if (temp.Right == null) break;
                    else temp = temp.Right;

                // connect right of temp to the right of current
                temp.Right = current.Right;
                // clear the right child of current
                current.Right = null;
                if (current == Root)
                {
                    Root = Root.Left;
                }
                else
                {
                    // check if current is left or right child of parent
                    bool isLeft = IsLeftChild(parent, current);
                    if (isLeft) parent.Left = current.Left;
                    else parent.Right = current.Left;
                    // set the left of current to null
                    current.Left = null;
                    current = null;
                }
            }

            if (deleteOptions == BinaryTreeDeleteOptions.ByCopying)
            {
                // go to the left subtree
                var temp = current.Left;

                var parentOfRightmost = current;
                // go to the rightmost node
                while (temp != null)
                {
                    if (temp.Right == null) break;
                    parentOfRightmost = temp;
                    temp = temp.Right;
                }

                current.Data = temp.Data;

                // check the location of child
                bool isLeft = IsLeftChild(parentOfRightmost, temp);
                if (isLeft) parentOfRightmost.Left = temp.Left;
                else parentOfRightmost.Right = temp.Left;
            }

            return deleted;
        }

        public bool IsLeftChild(BinaryTreeNode<T> parent, BinaryTreeNode<T> node)
        {
            if (parent.Left == node) return true;
            return false;
        }

        public int GetChildrenCount(BinaryTreeNode<T> node)
        {
            int count = 0;
            if (node.Left != null) count++;
            if (node.Right != null) count++;

            return count;
        }

        public void Insert(T data)
        {
            if (Root == null) Root = new BinaryTreeNode<T>(data);
            else
            {
                var current = Root;
                BinaryTreeNode<T> prev = null;
                while (current != null)
                {
                    prev = current;
                    int compare = Comparer<T>.Default.Compare(data, current.Data);
                    //check if data is < current
                    if (compare < 0) current = current.Left;
                    //check if data is > current
                    if (compare > 0) current = current.Right;


                }

                int comparePrev = Comparer<T>.Default.Compare(data, prev.Data);
                //check if data is < prev
                if (comparePrev < 0) prev.Left = new BinaryTreeNode<T>(data);
                //check if data is > prev
                if (comparePrev > 0) prev.Right = new BinaryTreeNode<T>(data);


            }
            Count++;

        }


        // Breadth First Traversal
        public IEnumerable<T> BreadthFirstTraversal() // IEnumerable is anything na naay list, naay queue, everything
        {
            var q = new Queue<BinaryTreeNode<T>>();
            var listToReturn = new List<T>();

            if (Root == null) return listToReturn;

            q.Enqueue(Root);

            while (q.Count > 0)
            {
                var node = q.Dequeue();
                if (node.Left != null) q.Enqueue(node.Left);
                if (node.Right != null) q.Enqueue(node.Right);

                listToReturn.Add(node.Data);
            }

            return listToReturn;

        }

        //For Depth-first Inorder 

        List<T> _inOrderResult;
        public IEnumerable<T> InOrderTraveral()
        {
            _inOrderResult = new List<T>();
            InOrderTraversal(Root);

            return _inOrderResult;
        }

        private void InOrderTraversal(BinaryTreeNode<T> Node)
        {
            if (Node == null) return;
            InOrderTraversal(Node.Left); // L
            _inOrderResult.Add(Node.Data); // V
            InOrderTraversal(Node.Right); // R
        }

        //PreOrder

        List<T> _preOrderResult;
        public IEnumerable<T> PreOrderTraveral()
        {
            _preOrderResult = new List<T>();
            PreOrderTraversal(Root);

            return _preOrderResult;
        }

        private void PreOrderTraversal(BinaryTreeNode<T> Node)
        {
            if (Node == null) return;
            _preOrderResult.Add(Node.Data);//V  
            PreOrderTraversal(Node.Left); // L
            PreOrderTraversal(Node.Right);//R
        }

        //PostOrder

        List<T> _postOrderResult;
        public IEnumerable<T> PostOrderTraveral()
        {
            _postOrderResult = new List<T>();
            PostOrderTraversal(Root);

            return _postOrderResult;
        }

        private void PostOrderTraversal(BinaryTreeNode<T> Node)
        {
            if (Node == null) return;
            PostOrderTraversal(Node.Left); //L
            PostOrderTraversal(Node.Right);//R
            _postOrderResult.Add(Node.Data);//V  
        }



        //Following the pseudocodes provided in the reporting for Balancing Trees


        public void CreateBackbone(BinaryTreeNode<T> root)
        {
            var temp = root;
            var grandparent = root;

            while (temp != null)
            {

                if (temp.Left != null)
                {
                    var child = temp.Left;
                    RightRotation(grandparent, temp, child);
                    temp = child;
                }
                else
                {
                    grandparent = temp;
                    temp = temp.Right;
                }
            }
        }


        private void LeftRotation(int rotations)
        {
            if(Root == null) return;
            var current = Root;
            var parent = current;
            var grandparent = current;

            while (rotations > 0)
            {
                if (current == null)
                {
                    return;
                }
                else if (current != null)
                {
                    current = current.Right;

                    if (parent == null)
                    {
                        return;
                    }
                    if (current != null) parent.Right = current.Left;

                    if (current != null) current.Left = parent;

                    if (current != null)
                    {
                        if (parent == Root) Root = current;
                        else grandparent.Right = current;
                    }

                    if(current != null) grandparent = current; // Move grandparent forward
                    if(current != null ) current = current.Right; // Move current forward
                    if(current != null) parent = current; // Move parent forward

                    rotations--;
                }

            }
        }

        private void RightRotation(BinaryTreeNode<T> grandparent, BinaryTreeNode<T> parent, BinaryTreeNode<T> child)
        {
            if (parent != Root) grandparent.Right = child;
            else Root = child;
            parent.Left = child.Right;
            child.Right = parent;
        }

        //This method will be called out when pressing the "BALANCE" button
        public void BalanceTree()
        {

            CreateBackbone(Root);
            CreateBalancedTree();
        }

        public void CreateBalancedTree() //For Balancing
        {
            int m = (int)Math.Pow(2, (int)Math.Log2(Count + 1)) - 1;
            LeftRotation(Count - m);

            while (m > 1)
            {
                m /= 2;
                LeftRotation(m);
            }
        }

    }
}
