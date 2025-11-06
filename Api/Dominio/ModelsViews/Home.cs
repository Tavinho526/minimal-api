using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalApi.Dominio.ModelsViews
{
    public struct Home
    {
        public string Menssagem { get => "Bem-vindo a API de veiculos - Minimal API"; }
        public string Doc { get => "/swagget"; }
    }
}