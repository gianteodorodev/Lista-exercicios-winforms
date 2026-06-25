using System;

namespace Atividade21
{
	public class Usuario
	{
		private string nome;
		
		public string Nome
		{
			get{return nome;}
			set{nome = value;}
		}
		
		public string VerificarUsuario()
		{
			if (nome == "Wilson" || nome == "Gloria")
			{
				return "Olá, Bem - Vindo (a), de volta!";
			}
			else
			{
				return "Acesso negado!";
			}
		}
	}
}
