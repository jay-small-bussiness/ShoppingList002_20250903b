using System;

[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji", Managed="Com.Atilika.Kuromoji")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.buffer", Managed="Com.Atilika.Kuromoji.Buffer")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.compile", Managed="Com.Atilika.Kuromoji.Compile")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.dict", Managed="Com.Atilika.Kuromoji.Dict")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.io", Managed="Com.Atilika.Kuromoji.IO")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.ipadic", Managed="Com.Atilika.Kuromoji.Ipadic")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.ipadic.compile", Managed="Com.Atilika.Kuromoji.Ipadic.Compile")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.trie", Managed="Com.Atilika.Kuromoji.Trie")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.util", Managed="Com.Atilika.Kuromoji.Util")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.atilika.kuromoji.viterbi", Managed="Com.Atilika.Kuromoji.Viterbi")]
[assembly:global::Android.Runtime.NamespaceMapping (Java = "com.yourapp.kana", Managed="Com.Yourapp.Kana")]

delegate char _JniMarshal_PP_C (IntPtr jnienv, IntPtr klass);
delegate int _JniMarshal_PP_I (IntPtr jnienv, IntPtr klass);
delegate IntPtr _JniMarshal_PP_L (IntPtr jnienv, IntPtr klass);
delegate short _JniMarshal_PP_S (IntPtr jnienv, IntPtr klass);
delegate void _JniMarshal_PP_V (IntPtr jnienv, IntPtr klass);
delegate bool _JniMarshal_PP_Z (IntPtr jnienv, IntPtr klass);
delegate int _JniMarshal_PPI_I (IntPtr jnienv, IntPtr klass, int p0);
delegate IntPtr _JniMarshal_PPI_L (IntPtr jnienv, IntPtr klass, int p0);
delegate void _JniMarshal_PPI_V (IntPtr jnienv, IntPtr klass, int p0);
delegate bool _JniMarshal_PPI_Z (IntPtr jnienv, IntPtr klass, int p0);
delegate int _JniMarshal_PPII_I (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate IntPtr _JniMarshal_PPII_L (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate void _JniMarshal_PPII_V (IntPtr jnienv, IntPtr klass, int p0, int p1);
delegate IntPtr _JniMarshal_PPIL_L (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1);
delegate bool _JniMarshal_PPIL_Z (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1);
delegate IntPtr _JniMarshal_PPILLIL_L (IntPtr jnienv, IntPtr klass, int p0, IntPtr p1, IntPtr p2, int p3, IntPtr p4);
delegate int _JniMarshal_PPL_I (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate IntPtr _JniMarshal_PPL_L (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate void _JniMarshal_PPL_V (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate bool _JniMarshal_PPL_Z (IntPtr jnienv, IntPtr klass, IntPtr p0);
delegate int _JniMarshal_PPLII_I (IntPtr jnienv, IntPtr klass, IntPtr p0, int p1, int p2);
delegate IntPtr _JniMarshal_PPLL_L (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate void _JniMarshal_PPLL_V (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1);
delegate void _JniMarshal_PPLLL_V (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1, IntPtr p2);
delegate void _JniMarshal_PPLLLZ_V (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1, IntPtr p2, bool p3);
delegate void _JniMarshal_PPLLZ_V (IntPtr jnienv, IntPtr klass, IntPtr p0, IntPtr p1, bool p2);
delegate IntPtr _JniMarshal_PPLZ_L (IntPtr jnienv, IntPtr klass, IntPtr p0, bool p1);
delegate void _JniMarshal_PPLZ_V (IntPtr jnienv, IntPtr klass, IntPtr p0, bool p1);
delegate IntPtr _JniMarshal_PPS_L (IntPtr jnienv, IntPtr klass, short p0);
delegate void _JniMarshal_PPSSS_V (IntPtr jnienv, IntPtr klass, short p0, short p1, short p2);
delegate IntPtr _JniMarshal_PPZ_L (IntPtr jnienv, IntPtr klass, bool p0);
#if !NET
namespace System.Runtime.Versioning {
    [System.Diagnostics.Conditional("NEVER")]
    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Enum | AttributeTargets.Event | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Method | AttributeTargets.Module | AttributeTargets.Property | AttributeTargets.Struct, AllowMultiple = true, Inherited = false)]
    internal sealed class SupportedOSPlatformAttribute : Attribute {
        public SupportedOSPlatformAttribute (string platformName) { }
    }
}
#endif

