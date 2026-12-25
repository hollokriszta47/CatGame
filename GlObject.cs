using Silk.NET.OpenGL;
using System;
namespace CatGame
{
    internal class GlObject : IDisposable
    {
        uint vao;
        uint vertices;
        uint colors;
        uint indices;

        uint indexArrayLength;

        GL Gl;

        private bool disposedValue;

        private GlObject(GL Gl, uint vao, uint vertices, uint colors, uint indices, uint indexArrayLength)
        {
            this.Gl = Gl;
            this.vao = vao;
            this.vertices = vertices;
            this.colors = colors;
            this.indices = indices;
            this.indexArrayLength = indexArrayLength;
        }

        internal static unsafe GlObject CreateGlObjectFromDescriptions(GL Gl, float[] vertexArray, float[] colorArray, uint[] indexArray)
        {
            uint vao = Gl.GenVertexArray();
            Gl.BindVertexArray(vao);

            uint vertices = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ArrayBuffer, vertices);
            Gl.BufferData(GLEnum.ArrayBuffer, (ReadOnlySpan<float>)vertexArray.AsSpan(), GLEnum.StaticDraw);

            Gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 0, null);
            Gl.EnableVertexAttribArray(0);

            Gl.BindBuffer(GLEnum.ArrayBuffer, 0);

            uint colors = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ArrayBuffer, colors);
            Gl.BufferData(GLEnum.ArrayBuffer, (ReadOnlySpan<float>)colorArray.AsSpan(), GLEnum.StaticDraw);

            Gl.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 0, null);
            Gl.EnableVertexAttribArray(1);

            Gl.BindBuffer(GLEnum.ArrayBuffer, 0);

            uint indices = Gl.GenBuffer();
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, indices);
            Gl.BufferData(GLEnum.ElementArrayBuffer, (ReadOnlySpan<uint>)indexArray.AsSpan(), GLEnum.StaticDraw);

            Gl.BindBuffer(GLEnum.ElementArrayBuffer, 0);
            Gl.BindVertexArray(0);

            return new GlObject(Gl, vao, vertices, colors, indices, (uint)indexArray.Length);
        }

        public static GlObject CreateTriangle(GL Gl)
        {
            float[] vertexArray =
            {
               0.0f,  0.5f, 0.0f,
               -0.5f, -0.5f, 0.0f,
               0.5f, -0.5f, 0.0f
            };

            float[] colorArray =
            {
                1.0f, 0.0f, 0.0f, 1.0f,
                0.0f, 1.0f, 0.0f, 1.0f,
                0.0f, 0.0f, 1.0f, 1.0f
            };

            uint[] indexArray =
            {
                0, 1, 2
            };

            return CreateGlObjectFromDescriptions(Gl, vertexArray, colorArray, indexArray);
        }

        public unsafe void Draw()
        {
            Gl.BindVertexArray(vao);
            Gl.BindBuffer(GLEnum.ElementArrayBuffer, indices);

            Gl.DrawElements(GLEnum.Triangles, indexArrayLength, GLEnum.UnsignedInt, null);

            Gl.BindBuffer(GLEnum.ElementArrayBuffer, 0);
            Gl.BindVertexArray(0);
        }
        protected virtual void Dispose(bool disposing)
        {
            if(!disposedValue)
            {
                if(disposing)
                {

                }
                Gl.DeleteBuffer(vertices);
                Gl.DeleteBuffer(colors);
                Gl.DeleteBuffer(indices);
                Gl.DeleteVertexArray(vao);
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
