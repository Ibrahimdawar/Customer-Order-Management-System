using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer_Order_Management_System.Models
{
	public class Customer
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string ContactInfo { get; set; }

		public Customer(int Id, string Name, String ContactInfo)
		{ 
			this.Id = Id;
			this.Name = Name;
			this.ContactInfo = ContactInfo;	


		}
	}
}
