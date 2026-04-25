using System.Runtime.InteropServices;

namespace AsmResolver.DotNet.TestCases.Fields
{
    /// <summary>
    /// Test cases for function pointer field signatures with various calling conventions.
    /// </summary>
    public unsafe class FunctionPointerFields
    {
        public delegate* unmanaged[Stdcall]<int, void> StdcallFnPtr;
        public delegate* unmanaged[Cdecl]<float, int> CdeclFnPtr;
        public delegate* unmanaged<int, int> UnmanagedDefaultFnPtr;
        public delegate* managed<string, bool> ManagedFnPtr;
    }
}
