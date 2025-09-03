using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Com.Atilika.Kuromoji.Compile {

	// Metadata.xml XPath interface reference: path="/api/package[@name='com.atilika.kuromoji.compile']/interface[@name='Compiler']"
	[Register ("com/atilika/kuromoji/compile/Compiler", "", "Com.Atilika.Kuromoji.Compile.ICompilerInvoker")]
	public partial interface ICompiler : IJavaObject, IJavaPeerable {
		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.compile']/interface[@name='Compiler']/method[@name='compile' and count(parameter)=0]"
		[Register ("compile", "()V", "GetCompileHandler:Com.Atilika.Kuromoji.Compile.ICompilerInvoker, ShoppingList002")]
		void Compile ();

	}

	[global::Android.Runtime.Register ("com/atilika/kuromoji/compile/Compiler", DoNotGenerateAcw=true)]
	internal partial class ICompilerInvoker : global::Java.Lang.Object, ICompiler {
		static readonly JniPeerMembers _members = new XAPeerMembers ("com/atilika/kuromoji/compile/Compiler", typeof (ICompilerInvoker));

		static IntPtr java_class_ref {
			get { return _members.JniPeerType.PeerReference.Handle; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		public override global::Java.Interop.JniPeerMembers JniPeerMembers {
			get { return _members; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		protected override IntPtr ThresholdClass {
			get { return class_ref; }
		}

		[global::System.Diagnostics.DebuggerBrowsable (global::System.Diagnostics.DebuggerBrowsableState.Never)]
		[global::System.ComponentModel.EditorBrowsable (global::System.ComponentModel.EditorBrowsableState.Never)]
		protected override global::System.Type ThresholdType {
			get { return _members.ManagedPeerType; }
		}

		IntPtr class_ref;

		public static ICompiler? GetObject (IntPtr handle, JniHandleOwnership transfer)
		{
			return global::Java.Lang.Object.GetObject<ICompiler> (handle, transfer);
		}

		static IntPtr Validate (IntPtr handle)
		{
			if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
				throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'com.atilika.kuromoji.compile.Compiler'.");
			return handle;
		}

		protected override void Dispose (bool disposing)
		{
			if (this.class_ref != IntPtr.Zero)
				JNIEnv.DeleteGlobalRef (this.class_ref);
			this.class_ref = IntPtr.Zero;
			base.Dispose (disposing);
		}

		public ICompilerInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
		{
			IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
			this.class_ref = JNIEnv.NewGlobalRef (local_ref);
			JNIEnv.DeleteLocalRef (local_ref);
		}

		static Delegate? cb_compile;
#pragma warning disable 0169
		static Delegate GetCompileHandler ()
		{
			if (cb_compile == null)
				cb_compile = JNINativeWrapper.CreateDelegate (new _JniMarshal_PP_V (n_Compile));
			return cb_compile;
		}

		static void n_Compile (IntPtr jnienv, IntPtr native__this)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Compile.ICompiler> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			__this.Compile ();
		}
#pragma warning restore 0169

		IntPtr id_compile;
		public unsafe void Compile ()
		{
			if (id_compile == IntPtr.Zero)
				id_compile = JNIEnv.GetMethodID (class_ref, "compile", "()V");
			JNIEnv.CallVoidMethod (((global::Java.Lang.Object) this).Handle, id_compile);
		}

	}
}
