using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Com.Atilika.Kuromoji.Viterbi {

	// Metadata.xml XPath interface reference: path="/api/package[@name='com.atilika.kuromoji.viterbi']/interface[@name='TokenFactory']"
	[Register ("com/atilika/kuromoji/viterbi/TokenFactory", "", "Com.Atilika.Kuromoji.Viterbi.ITokenFactoryInvoker")]
	[global::Java.Interop.JavaTypeParameters (new string [] {"T extends com.atilika.kuromoji.TokenBase"})]
	public partial interface ITokenFactory : IJavaObject, IJavaPeerable {
		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.viterbi']/interface[@name='TokenFactory']/method[@name='createToken' and count(parameter)=5 and parameter[1][@type='int'] and parameter[2][@type='java.lang.String'] and parameter[3][@type='com.atilika.kuromoji.viterbi.ViterbiNode.Type'] and parameter[4][@type='int'] and parameter[5][@type='com.atilika.kuromoji.dict.Dictionary']]"
		[Register ("createToken", "(ILjava/lang/String;Lcom/atilika/kuromoji/viterbi/ViterbiNode$Type;ILcom/atilika/kuromoji/dict/Dictionary;)Lcom/atilika/kuromoji/TokenBase;", "GetCreateToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_Handler:Com.Atilika.Kuromoji.Viterbi.ITokenFactoryInvoker, ShoppingList002")]
		global::Java.Lang.Object? CreateToken (int p0, string? p1, global::Com.Atilika.Kuromoji.Viterbi.ViterbiNode.Type? p2, int p3, global::Com.Atilika.Kuromoji.Dict.IDictionary? p4);

	}

	[global::Android.Runtime.Register ("com/atilika/kuromoji/viterbi/TokenFactory", DoNotGenerateAcw=true)]
	internal partial class ITokenFactoryInvoker : global::Java.Lang.Object, ITokenFactory {
		static readonly JniPeerMembers _members = new XAPeerMembers ("com/atilika/kuromoji/viterbi/TokenFactory", typeof (ITokenFactoryInvoker));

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

		public static ITokenFactory? GetObject (IntPtr handle, JniHandleOwnership transfer)
		{
			return global::Java.Lang.Object.GetObject<ITokenFactory> (handle, transfer);
		}

		static IntPtr Validate (IntPtr handle)
		{
			if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
				throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'com.atilika.kuromoji.viterbi.TokenFactory'.");
			return handle;
		}

		protected override void Dispose (bool disposing)
		{
			if (this.class_ref != IntPtr.Zero)
				JNIEnv.DeleteGlobalRef (this.class_ref);
			this.class_ref = IntPtr.Zero;
			base.Dispose (disposing);
		}

		public ITokenFactoryInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
		{
			IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
			this.class_ref = JNIEnv.NewGlobalRef (local_ref);
			JNIEnv.DeleteLocalRef (local_ref);
		}

		static Delegate? cb_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_;
#pragma warning disable 0169
		static Delegate GetCreateToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_Handler ()
		{
			if (cb_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_ == null)
				cb_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_ = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPILLIL_L (n_CreateToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_));
			return cb_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_;
		}

		static IntPtr n_CreateToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_ (IntPtr jnienv, IntPtr native__this, int p0, IntPtr native_p1, IntPtr native_p2, int p3, IntPtr native_p4)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Viterbi.ITokenFactory> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			var p1 = JNIEnv.GetString (native_p1, JniHandleOwnership.DoNotTransfer);
			var p2 = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Viterbi.ViterbiNode.Type> (native_p2, JniHandleOwnership.DoNotTransfer);
			var p4 = (global::Com.Atilika.Kuromoji.Dict.IDictionary?)global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (native_p4, JniHandleOwnership.DoNotTransfer);
			IntPtr __ret = JNIEnv.ToLocalJniHandle (__this.CreateToken (p0, p1, p2, p3, p4));
			return __ret;
		}
#pragma warning restore 0169

		IntPtr id_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_;
		public unsafe global::Java.Lang.Object? CreateToken (int p0, string? p1, global::Com.Atilika.Kuromoji.Viterbi.ViterbiNode.Type? p2, int p3, global::Com.Atilika.Kuromoji.Dict.IDictionary? p4)
		{
			if (id_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_ == IntPtr.Zero)
				id_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_ = JNIEnv.GetMethodID (class_ref, "createToken", "(ILjava/lang/String;Lcom/atilika/kuromoji/viterbi/ViterbiNode$Type;ILcom/atilika/kuromoji/dict/Dictionary;)Lcom/atilika/kuromoji/TokenBase;");
			IntPtr native_p1 = JNIEnv.NewString ((string?)p1);
			JValue* __args = stackalloc JValue [5];
			__args [0] = new JValue (p0);
			__args [1] = new JValue (native_p1);
			__args [2] = new JValue ((p2 == null) ? IntPtr.Zero : ((global::Java.Lang.Object) p2).Handle);
			__args [3] = new JValue (p3);
			__args [4] = new JValue ((p4 == null) ? IntPtr.Zero : ((global::Java.Lang.Object) p4).Handle);
			var __ret = (global::Java.Lang.Object?) global::Java.Lang.Object.GetObject<global::Java.Lang.Object> (JNIEnv.CallObjectMethod (((global::Java.Lang.Object) this).Handle, id_createToken_ILjava_lang_String_Lcom_atilika_kuromoji_viterbi_ViterbiNode_Type_ILcom_atilika_kuromoji_dict_Dictionary_, __args), JniHandleOwnership.TransferLocalRef);
			JNIEnv.DeleteLocalRef (native_p1);
			return __ret;
		}

	}
}
