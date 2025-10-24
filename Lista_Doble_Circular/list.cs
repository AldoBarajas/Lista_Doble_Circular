using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Doble_Circular
{
	internal class list
	{
		private Node head;
		public Node Head
		{
			get { return head; }
			set { head = value; }
		}

		public list()
		{
			this.head = null;
		}

		public void Add(Node n)
		{
			if (head == null)
			{
				head = n;
				head.Next = head;
				head.Back = head;
				return;
			}

			Node h = head;
			Node last = head.Back;

			// Si el nuevo dato es menor que el primero → insertar al inicio
			if (n.Data < head.Data)
			{
				n.Next = head;
				n.Back = last;
				last.Next = n;
				head.Back = n;
				head = n;
				return;
			}

			// Buscar la posición ordenada
			do
			{
				if (n.Data < h.Next.Data)
				{
					n.Next = h.Next;
					n.Back = h;
					h.Next.Back = n;
					h.Next = n;
					return;
				}
				h = h.Next;
			} while (h != head);

			// Insertar al final (mayor que todos)
			last = head.Back;
			last.Next = n;
			n.Back = last;
			n.Next = head;
			head.Back = n;
		}

		public void Remove(int data)
		{
			if (head == null)
				return;

			Node h = head;

			// Si solo hay un nodo
			if (head.Next == head && head.Data == data)
			{
				head = null;
				return;
			}

			// Si el nodo a eliminar es el primero
			if (head.Data == data)
			{
				Node last = head.Back;
				head = head.Next;
				head.Back = last;
				last.Next = head;
				return;
			}

			do
			{
				if (h.Next.Data == data)
				{
					Node target = h.Next;
					h.Next = target.Next;
					target.Next.Back = h;
					// Si el que eliminamos era el head
					if (target == head)
						head = target.Next;
					return;
				}
				h = h.Next;
			} while (h != head);
		}

		public bool Exists(int data)
		{
			if (head == null)
				return false;

			Node h = head;
			do
			{
				if (h.Data == data)
					return true;
				h = h.Next;
			} while (h != head);

			return false;
		}

		public int Count()
		{
			if (head == null)
				return 0;

			int count = 0;
			Node h = head;
			do
			{
				count++;
				h = h.Next;
			} while (h != head);

			return count;
		}

		public string Show()
		{
			if (head == null)
				return "Empty List";

			string datas = "";
			int i = 0;
			Node h = head;
			do
			{
				datas += $"Node [{i}] Data: {h}" + Environment.NewLine;
				h = h.Next;
				i++;
			} while (h != head);

			return datas;
		}

		public string ReverseShow()
		{
			if (head == null)
				return "Empty List";

			string datas = "";
			int i = Count() - 1;
			Node h = head.Back;
			do
			{
				datas += $"Node [{i}] {h}" + Environment.NewLine;
				h = h.Back;
				i--;
			} while (h != head.Back);

			return datas;
		}

		public void Clear()
		{
			head = null;
		}

		public override string ToString()
		{
			if (head == null)
				return "Empty List";

			string s = "";
			Node h = head;
			do
			{
				s += h.ToString() + Environment.NewLine;
				h = h.Next;
			} while (h != head);

			return s;
		}
	}
}
