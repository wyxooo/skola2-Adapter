using Adapter;
using System;
using System.Drawing;


namespace Program
{
    //Testovací třída 
    class ProgramMain
    {
        static void Main(string[] args)
        {

            Shape adaptedRectangle = new RectangleAdapter();
            DrawingApp app = new DrawingApp(adaptedRectangle);
            app.render();

            //

        }
    }
}