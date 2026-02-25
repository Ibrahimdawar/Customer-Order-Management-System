using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer_Order_Management_System.Models
{
	public class Order
	{
		public int Id { get; set; }
		public int CustomerId { get; set; }
		public DateTime OrderDate { get; set; }
		public List<int> ProductIds { get; set; }
		public Decimal TotalAmount { get; set; }

		public Order()
		{ 
		 ProductIds = new List<int>();

		}

		public Order(int Id, int CustomerId, DateTime OrderDate, List<int> ProductIds, Decimal TotalAmount)
		{ 
			this.Id = Id;
			this.CustomerId = CustomerId;
			this.OrderDate = OrderDate;
			this.ProductIds = ProductIds;
			this.TotalAmount = TotalAmount;
		}


	}
}
