using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema_csharp
{
	public interface Flower
	{
		void function();
	}

	class Petal : Flower
	{
		public void function()
		{
			Console.WriteLine("The interface is working");
		}
	}
}
