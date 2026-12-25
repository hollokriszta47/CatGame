using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace CatGame
{
    internal class Program
    {
        private static IWindow glWindow = null!;
        private static GL Gl = null!;

        static void Main(string[] args)
        {
            WindowOptions options = WindowOptions.Default;
            options.Title = "CatGame";
            options.Size = new Vector2D<int>(800, 800);


            glWindow = Window.Create(options);

            glWindow.Load += GlWindow_Load;
            glWindow.Render += GlWindow_Render;
            glWindow.Closing += GlWindow_Closing;

            glWindow.Run();
        }

        private static void GlWindow_Load()
        {
            Gl = glWindow.CreateOpenGL();
            Gl.ClearColor(0.5f, 0.75f, 0.95f, 1.0f);

            glWindow.FramebufferResize += s =>
            {
                Gl.Viewport(s);
            };
        }
        private static void GlWindow_Render(double deltaTime)
        {
            Gl.Clear(ClearBufferMask.ColorBufferBit);
        }

        private static void GlWindow_Closing()
        {
            Gl.Dispose();
        }
    }
}