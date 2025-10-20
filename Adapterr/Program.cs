using System;

namespace Adapter
{




    //Zadání:
    //Představte si, že máme starou třídu pro vykreslování obdélníku a nový systém, který
    //očekává objekty s jednotným rozhraním Shape.Vaším úkolem je vytvořit třídu
    //RectangleAdapter, která umožní použít LegacyRectangle jako objekt typu Shape.


    //



    // Starý kód, který nemůžeme měnit
    class LegacyRectangle
    {
        public void draw(int x, int y, int width, int height)
        {
            Console.WriteLine($"Drawing rectangle at ({x}, {y}) with width {width} and heigh {height}");
        }




    }


    // Nové rozhraní, které očekává klient

    interface Shape
    {
        void DrawShape();
    }



    // Třída, která používá nové rozhraní
    class DrawingApp
    {
        private Shape shape;
        public DrawingApp(Shape shape)
        {
            this.shape = shape;
        }
        public void render()
        {
            shape.DrawShape();
        }
    }






    class RectangleAdapter : Shape
    {
        private LegacyRectangle
            legacyRectangle;


        public RectangleAdapter()
        {
            legacyRectangle = new LegacyRectangle();
        }

        public void DrawShape()
        {
            legacyRectangle.draw(10, 20, 30, 40);
        }
    }









}
