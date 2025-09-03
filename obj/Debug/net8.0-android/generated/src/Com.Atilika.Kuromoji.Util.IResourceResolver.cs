using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Com.Atilika.Kuromoji.Util {

	// Metadata.xml XPath interface reference: path="/api/package[@name='com.atilika.kuromoji.util']/interface[@name='ResourceResolver']"
	[Register ("com/atilika/kuromoji/util/ResourceResolver", "", "Com.Atilika.Kuromoji.Util.IResourceResolverInvoker")]
	public partial interface IResourceResolver : IJavaObject, IJavaPeerable {
		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.util']/interface[@name='ResourceResolver']/method[@name='resolve' and count(parameter)=1 and parameter[1][@type='java.lang.String']]"
		[Register ("resolve", "(Ljava/lang/String;)Ljava/io/InputStream;", "GetResolve_Ljava_lang_String_Handler:Com.Atilika.Kuromoji.Util.IResourceResolverInvoker, ShoppingList002")]
		global::System.IO.Stream? Resolve (string? p0);

	}

	[global::Android.Runtime.Register ("com/atilika/kuromoji/util/ResourceResolver", DoNotGenerateAcw=true)]
	internal partial class IResourceResolverInvoker : global::Java.Lang.Object, IResourceResolver {
		static readonly JniPeerMembers _members = new XAPeerMembers ("com/atilika/kuromoji/util/ResourceResolver", typeof (IResourceResolverInvoker));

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

		public static IResourceResolver? GetObject (IntPtr handle, JniHandleOwnership transfer)
		{
			return global::Java.Lang.Object.GetObject<IResourceResolver> (handle, transfer);
		}

		static IntPtr Validate (IntPtr handle)
		{
			if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
				throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'com.atilika.kuromoji.util.ResourceResolver'.");
			return handle;
		}

		protected override void Dispose (bool disposing)
		{
			if (this.class_ref != IntPtr.Zero)
				JNIEnv.DeleteGlobalRef (this.class_ref);
			this.class_ref = IntPtr.Zero;
			base.Dispose (disposing);
		}

		public IResourceResolverInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
		{
			IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
			this.class_ref = JNIEnv.NewGlobalRef (local_ref);
			JNIEnv.DeleteLocalRef (local_ref);
		}

		static Delegate? cb_resolve_Ljava_lang_String_;
#pragma warning disable 0169
		static Delegate GetResolve_Ljava_lang_String_Handler ()
		{
			if (cb_resolve_Ljava_lang_String_ == null)
				cb_resolve_Ljava_lang_String_ = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPL_L (n_Resolve_Ljava_lang_String_));
			return cb_resolve_Ljava_lang_String_;
		}

		static IntPtr n_Resolve_Ljava_lang_String_ (IntPtr jnienv, IntPtr native__this, IntPtr native_p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Util.IResourceResolver> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			var p0 = JNIEnv.GetString (native_p0, JniHandleOwnership.DoNotTransfer);
			IntPtr __ret = global::Android.Runtime.InputStreamAdapter.ToLocalJniHandle (__this.Resolve (p0));
			return __ret;
		}
#pragma warning restore 0169

		IntPtr id_resolve_Ljava_lang_String_;
		public unsafe global::System.IO.Stream? Resolve (string? p0)
		{
			if (id_resolve_Ljava_lang_String_ == IntPtr.Zero)
				id_resolve_Ljava_lang_String_ = JNIEnv.GetMethodID (class_ref, "resolve", "(Ljava/lang/String;)Ljava/io/InputStream;");
			IntPtr native_p0 = JNIEnv.NewString ((string?)p0);
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (native_p0);
			var __ret = global::Android.Runtime.InputStreamInvoker.FromJniHandle (JNIEnv.CallObjectMethod (((global::Java.Lang.Object) this).Handle, id_resolve_Ljava_lang_String_, __args), JniHandleOwnership.TransferLocalRef);
			JNIEnv.DeleteLocalRef (native_p0);
			return __ret;
		}

	}
}
