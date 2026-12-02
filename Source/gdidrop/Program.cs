using System;
using System.Runtime.InteropServices;

namespace gdidrop
{
    class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length != 0)
                return CommandLine.Run(args[0], Console.Out);

            Console.WriteLine(CommandLine.Usage);
            FreeConsole();
            using (var form = new Form1())
            {
                form.ShowDialog();
            }

            return 0;
        }
    }
}
