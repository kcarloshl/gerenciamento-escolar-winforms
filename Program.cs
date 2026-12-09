using System;
using System.Windows.Forms;
using GerenciamentoEscolar.Forms;

namespace GerenciamentoEscolar;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.Run(new NavegacaoContext());
    }
}
