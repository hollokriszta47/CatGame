using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System.Reflection;

namespace CatGame
{
    internal class Program
    {
        private static IWindow glWindow = null!;
        private static GL Gl = null!;

        private static uint program;
        private static GlObject triangle = null!;

        private const string ModelMatrixVariableName = "model";
        private const string ViewMatrixVariableName = "view";
        private const string ProjectionMatrixVariableName = "projection";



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

            SetUpGlProgramAndShaders();
            Gl.UseProgram(program);
            triangle = GlObject.CreateTriangle(Gl);


            glWindow.FramebufferResize += s =>
            {
                Gl.Viewport(s);
            };
        }
        private static void GlWindow_Render(double deltaTime)
        {
            Gl.Clear(ClearBufferMask.ColorBufferBit);

            if (glWindow.FramebufferSize.Y == 0)
            {
                return;
            }

            SetViewMatrix();
            SetProjectionMatrix();

            Matrix4X4<float> modelMatrix = Matrix4X4<float>.Identity;
            SetModelMatrix(modelMatrix);

            triangle.Draw();
        }

        private static void GlWindow_Closing()
        {
            triangle.Dispose();
            Gl.DeleteProgram(program);
            Gl.Dispose();
        }

        private static string GetEmbeddedResourceString(string resourceName)
        {
            var resourceFullName = Assembly.GetExecutingAssembly().GetName().Name + "." + resourceName;
            using(var resStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceFullName))
            using (StreamReader srResStream = new StreamReader(resStream!))
            {
                var text = srResStream.ReadToEnd();
                return text;
            }
        }

        private static void SetUpGlProgramAndShaders()
        {
            uint vshader = Gl.CreateShader(ShaderType.VertexShader);
            uint fshader = Gl.CreateShader(ShaderType.FragmentShader);

            var vertexShaderSource = GetEmbeddedResourceString("Shaders.VertexShader.vert");
            Gl.ShaderSource(vshader, vertexShaderSource);
            Gl.CompileShader(vshader);

            Gl.GetShader(vshader, ShaderParameterName.CompileStatus, out int vStatus);
            if(vStatus != (int)GLEnum.True)
            {
                throw new Exception("Vertex shader failed to compile: " + Gl.GetShaderInfoLog(vshader));
            }

            var fragmentShaderSource = GetEmbeddedResourceString("Shaders.FragmentShader.frag");
            Gl.ShaderSource(fshader, fragmentShaderSource);
            Gl.CompileShader(fshader);

            Gl.GetShader(fshader, ShaderParameterName.CompileStatus, out int fStatus);
            if(fStatus != (int)GLEnum.True)
            {
                throw new Exception("Fragment shader failed to compile: " + Gl.GetShaderInfoLog(fshader));
            }

            program = Gl.CreateProgram();

            Gl.AttachShader(program, vshader);
            Gl.AttachShader(program, fshader);

            Gl.LinkProgram(program);

            Gl.DetachShader(program, vshader);
            Gl.DetachShader(program, fshader);

            Gl.DeleteShader(vshader);
            Gl.DeleteShader(fshader);

            Gl.GetProgram(program, GLEnum.LinkStatus, out int status);
            if(status == 0)
            {
                throw new Exception("Error linking shader: " + Gl.GetProgramInfoLog(program));
            }
        }

        private static void CheckError()
        {
            var error = (ErrorCode)Gl.GetError();
            if (error != ErrorCode.NoError)
            {
                throw new Exception("Gl.GetError() returned " + error.ToString());
            }
        }

        private static unsafe void SetModelMatrix(Matrix4X4<float> modelMatrix)
        {
            int location = Gl.GetUniformLocation(program, ModelMatrixVariableName);

            if(location == -1)
            {
                throw new Exception($"{ModelMatrixVariableName} uniform not found on shader");
            }

            Gl.UniformMatrix4(location, 1, false, (float*)&modelMatrix);
            CheckError();
        }

        private static unsafe void SetViewMatrix()
        {
            var viewMatrix = Matrix4X4.CreateLookAt(
                new Vector3D<float>(0f, 0f, 3f),
                new Vector3D<float>(0f, 0f, 0f),
                new Vector3D<float>(0f, 1f, 0f));

            int location = Gl.GetUniformLocation(program, ViewMatrixVariableName);
            if(location == - 1)
            {
                throw new Exception($"{ViewMatrixVariableName} uniform not found on shader");
            }
            Gl.UniformMatrix4(location, 1, false, (float*)&viewMatrix);
            CheckError();
        }

        private static unsafe void SetProjectionMatrix()
        {
            var projectionMatrix = Matrix4X4.CreatePerspectiveFieldOfView<float>((float)(Math.PI / 2), (float)glWindow.FramebufferSize.X / glWindow.FramebufferSize.Y, 0.1f, 100f);
            int location = Gl.GetUniformLocation(program, ProjectionMatrixVariableName);
            if (location == -1)
            {
                throw new Exception($"{ProjectionMatrixVariableName} uniform not found on shader");
            }
            Gl.UniformMatrix4(location, 1, false, (float*)&projectionMatrix);
            CheckError();
        }
    }
}