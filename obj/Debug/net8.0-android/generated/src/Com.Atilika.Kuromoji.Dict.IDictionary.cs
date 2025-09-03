using System;
using System.Collections.Generic;
using Android.Runtime;
using Java.Interop;

namespace Com.Atilika.Kuromoji.Dict {

	// Metadata.xml XPath interface reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']"
	[Register ("com/atilika/kuromoji/dict/Dictionary", "", "Com.Atilika.Kuromoji.Dict.IDictionaryInvoker")]
	public partial interface IDictionary : IJavaObject, IJavaPeerable {
		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getAllFeatures' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getAllFeatures", "(I)Ljava/lang/String;", "GetGetAllFeatures_IHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		string? GetAllFeatures (int p0);

		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getAllFeaturesArray' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getAllFeaturesArray", "(I)[Ljava/lang/String;", "GetGetAllFeaturesArray_IHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		string[]? GetAllFeaturesArray (int p0);

		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getFeature' and count(parameter)=2 and parameter[1][@type='int'] and parameter[2][@type='int...']]"
		[Register ("getFeature", "(I[I)Ljava/lang/String;", "GetGetFeature_IarrayIHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		string? GetFeature (int p0, params int[]? p1);

		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getLeftId' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getLeftId", "(I)I", "GetGetLeftId_IHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		int GetLeftId (int p0);

		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getRightId' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getRightId", "(I)I", "GetGetRightId_IHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		int GetRightId (int p0);

		// Metadata.xml XPath method reference: path="/api/package[@name='com.atilika.kuromoji.dict']/interface[@name='Dictionary']/method[@name='getWordCost' and count(parameter)=1 and parameter[1][@type='int']]"
		[Register ("getWordCost", "(I)I", "GetGetWordCost_IHandler:Com.Atilika.Kuromoji.Dict.IDictionaryInvoker, ShoppingList002")]
		int GetWordCost (int p0);

	}

	[global::Android.Runtime.Register ("com/atilika/kuromoji/dict/Dictionary", DoNotGenerateAcw=true)]
	internal partial class IDictionaryInvoker : global::Java.Lang.Object, IDictionary {
		static readonly JniPeerMembers _members = new XAPeerMembers ("com/atilika/kuromoji/dict/Dictionary", typeof (IDictionaryInvoker));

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

		public static IDictionary? GetObject (IntPtr handle, JniHandleOwnership transfer)
		{
			return global::Java.Lang.Object.GetObject<IDictionary> (handle, transfer);
		}

		static IntPtr Validate (IntPtr handle)
		{
			if (!JNIEnv.IsInstanceOf (handle, java_class_ref))
				throw new InvalidCastException ($"Unable to convert instance of type '{JNIEnv.GetClassNameFromInstance (handle)}' to type 'com.atilika.kuromoji.dict.Dictionary'.");
			return handle;
		}

		protected override void Dispose (bool disposing)
		{
			if (this.class_ref != IntPtr.Zero)
				JNIEnv.DeleteGlobalRef (this.class_ref);
			this.class_ref = IntPtr.Zero;
			base.Dispose (disposing);
		}

		public IDictionaryInvoker (IntPtr handle, JniHandleOwnership transfer) : base (Validate (handle), transfer)
		{
			IntPtr local_ref = JNIEnv.GetObjectClass (((global::Java.Lang.Object) this).Handle);
			this.class_ref = JNIEnv.NewGlobalRef (local_ref);
			JNIEnv.DeleteLocalRef (local_ref);
		}

		static Delegate? cb_getAllFeatures_I;
#pragma warning disable 0169
		static Delegate GetGetAllFeatures_IHandler ()
		{
			if (cb_getAllFeatures_I == null)
				cb_getAllFeatures_I = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPI_L (n_GetAllFeatures_I));
			return cb_getAllFeatures_I;
		}

		static IntPtr n_GetAllFeatures_I (IntPtr jnienv, IntPtr native__this, int p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			return JNIEnv.NewString (__this.GetAllFeatures (p0));
		}
#pragma warning restore 0169

		IntPtr id_getAllFeatures_I;
		public unsafe string? GetAllFeatures (int p0)
		{
			if (id_getAllFeatures_I == IntPtr.Zero)
				id_getAllFeatures_I = JNIEnv.GetMethodID (class_ref, "getAllFeatures", "(I)Ljava/lang/String;");
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (p0);
			return JNIEnv.GetString (JNIEnv.CallObjectMethod (((global::Java.Lang.Object) this).Handle, id_getAllFeatures_I, __args), JniHandleOwnership.TransferLocalRef);
		}

		static Delegate? cb_getAllFeaturesArray_I;
#pragma warning disable 0169
		static Delegate GetGetAllFeaturesArray_IHandler ()
		{
			if (cb_getAllFeaturesArray_I == null)
				cb_getAllFeaturesArray_I = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPI_L (n_GetAllFeaturesArray_I));
			return cb_getAllFeaturesArray_I;
		}

		static IntPtr n_GetAllFeaturesArray_I (IntPtr jnienv, IntPtr native__this, int p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			return JNIEnv.NewArray (__this.GetAllFeaturesArray (p0));
		}
#pragma warning restore 0169

		IntPtr id_getAllFeaturesArray_I;
		public unsafe string[]? GetAllFeaturesArray (int p0)
		{
			if (id_getAllFeaturesArray_I == IntPtr.Zero)
				id_getAllFeaturesArray_I = JNIEnv.GetMethodID (class_ref, "getAllFeaturesArray", "(I)[Ljava/lang/String;");
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (p0);
			return (string[]?) JNIEnv.GetArray (JNIEnv.CallObjectMethod (((global::Java.Lang.Object) this).Handle, id_getAllFeaturesArray_I, __args), JniHandleOwnership.TransferLocalRef, typeof (string));
		}

		static Delegate? cb_getFeature_IarrayI;
#pragma warning disable 0169
		static Delegate GetGetFeature_IarrayIHandler ()
		{
			if (cb_getFeature_IarrayI == null)
				cb_getFeature_IarrayI = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPIL_L (n_GetFeature_IarrayI));
			return cb_getFeature_IarrayI;
		}

		static IntPtr n_GetFeature_IarrayI (IntPtr jnienv, IntPtr native__this, int p0, IntPtr native_p1)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			var p1 = (int[]?) JNIEnv.GetArray (native_p1, JniHandleOwnership.DoNotTransfer, typeof (int));
			IntPtr __ret = JNIEnv.NewString (__this.GetFeature (p0, p1));
			if (p1 != null)
				JNIEnv.CopyArray (p1, native_p1);
			return __ret;
		}
#pragma warning restore 0169

		IntPtr id_getFeature_IarrayI;
		public unsafe string? GetFeature (int p0, params int[]? p1)
		{
			if (id_getFeature_IarrayI == IntPtr.Zero)
				id_getFeature_IarrayI = JNIEnv.GetMethodID (class_ref, "getFeature", "(I[I)Ljava/lang/String;");
			IntPtr native_p1 = JNIEnv.NewArray (p1);
			JValue* __args = stackalloc JValue [2];
			__args [0] = new JValue (p0);
			__args [1] = new JValue (native_p1);
			var __ret = JNIEnv.GetString (JNIEnv.CallObjectMethod (((global::Java.Lang.Object) this).Handle, id_getFeature_IarrayI, __args), JniHandleOwnership.TransferLocalRef);
			if (p1 != null) {
				JNIEnv.CopyArray (native_p1, p1);
				JNIEnv.DeleteLocalRef (native_p1);
			}
			return __ret;
		}

		static Delegate? cb_getLeftId_I;
#pragma warning disable 0169
		static Delegate GetGetLeftId_IHandler ()
		{
			if (cb_getLeftId_I == null)
				cb_getLeftId_I = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPI_I (n_GetLeftId_I));
			return cb_getLeftId_I;
		}

		static int n_GetLeftId_I (IntPtr jnienv, IntPtr native__this, int p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			return __this.GetLeftId (p0);
		}
#pragma warning restore 0169

		IntPtr id_getLeftId_I;
		public unsafe int GetLeftId (int p0)
		{
			if (id_getLeftId_I == IntPtr.Zero)
				id_getLeftId_I = JNIEnv.GetMethodID (class_ref, "getLeftId", "(I)I");
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (p0);
			return JNIEnv.CallIntMethod (((global::Java.Lang.Object) this).Handle, id_getLeftId_I, __args);
		}

		static Delegate? cb_getRightId_I;
#pragma warning disable 0169
		static Delegate GetGetRightId_IHandler ()
		{
			if (cb_getRightId_I == null)
				cb_getRightId_I = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPI_I (n_GetRightId_I));
			return cb_getRightId_I;
		}

		static int n_GetRightId_I (IntPtr jnienv, IntPtr native__this, int p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			return __this.GetRightId (p0);
		}
#pragma warning restore 0169

		IntPtr id_getRightId_I;
		public unsafe int GetRightId (int p0)
		{
			if (id_getRightId_I == IntPtr.Zero)
				id_getRightId_I = JNIEnv.GetMethodID (class_ref, "getRightId", "(I)I");
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (p0);
			return JNIEnv.CallIntMethod (((global::Java.Lang.Object) this).Handle, id_getRightId_I, __args);
		}

		static Delegate? cb_getWordCost_I;
#pragma warning disable 0169
		static Delegate GetGetWordCost_IHandler ()
		{
			if (cb_getWordCost_I == null)
				cb_getWordCost_I = JNINativeWrapper.CreateDelegate (new _JniMarshal_PPI_I (n_GetWordCost_I));
			return cb_getWordCost_I;
		}

		static int n_GetWordCost_I (IntPtr jnienv, IntPtr native__this, int p0)
		{
			var __this = global::Java.Lang.Object.GetObject<global::Com.Atilika.Kuromoji.Dict.IDictionary> (jnienv, native__this, JniHandleOwnership.DoNotTransfer)!;
			return __this.GetWordCost (p0);
		}
#pragma warning restore 0169

		IntPtr id_getWordCost_I;
		public unsafe int GetWordCost (int p0)
		{
			if (id_getWordCost_I == IntPtr.Zero)
				id_getWordCost_I = JNIEnv.GetMethodID (class_ref, "getWordCost", "(I)I");
			JValue* __args = stackalloc JValue [1];
			__args [0] = new JValue (p0);
			return JNIEnv.CallIntMethod (((global::Java.Lang.Object) this).Handle, id_getWordCost_I, __args);
		}

	}
}
