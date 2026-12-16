/*
				   File: type_SdtTimeVaultSpendInputs_TimeVaultSpendInput
			Description: TimeVaultSpendInputs
				 Author: Nemo 🐠 for C# (.NET) version 18.0.16.189595
		   Program type: Callable routine
			  Main DBMS: 
*/
using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using GeneXus.Http.Server;
using System.Reflection;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

using GeneXus.Programs;
using GeneXus.Programs.wallet;

namespace GeneXus.Programs.wallet.registered
{
	[XmlRoot(ElementName="TimeVaultSpendInput")]
	[XmlType(TypeName="TimeVaultSpendInput" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtTimeVaultSpendInputs_TimeVaultSpendInput : GxUserType
	{
		public SdtTimeVaultSpendInputs_TimeVaultSpendInput( )
		{
			/* Constructor for serialization */
			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Txhex = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Ownerpubkey = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Secret = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Privatekey = "";


		}

		public SdtTimeVaultSpendInputs_TimeVaultSpendInput(IGxContext context)
		{
			this.context = context;	
			initialize();
		}

		#region Json
		private static Hashtable mapper;
		public override string JsonMap(string value)
		{
			if (mapper == null)
			{
				mapper = new Hashtable();
			}
			return (string)mapper[value]; ;
		}

		public override void ToJSON()
		{
			ToJSON(true) ;
			return;
		}

		public override void ToJSON(bool includeState)
		{
			AddObjectProperty("TxHex", gxTpr_Txhex, false);


			AddObjectProperty("Vout", gxTpr_Vout, false);


			AddObjectProperty("OwnerPubKey", gxTpr_Ownerpubkey, false);


			AddObjectProperty("UnixTime", gxTpr_Unixtime, false);


			AddObjectProperty("Secret", gxTpr_Secret, false);


			AddObjectProperty("PrivateKey", gxTpr_Privatekey, false);

			if (gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys != null)
			{
				AddObjectProperty("MemberPubKeys", gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys, false);
			}

			AddObjectProperty("Sequence", gxTpr_Sequence, false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="TxHex")]
		[XmlElement(ElementName="TxHex")]
		public string gxTpr_Txhex
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Txhex; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Txhex = value;
				SetDirty("Txhex");
			}
		}




		[SoapElement(ElementName="Vout")]
		[XmlElement(ElementName="Vout")]
		public int gxTpr_Vout
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Vout; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Vout = value;
				SetDirty("Vout");
			}
		}




		[SoapElement(ElementName="OwnerPubKey")]
		[XmlElement(ElementName="OwnerPubKey")]
		public string gxTpr_Ownerpubkey
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Ownerpubkey; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Ownerpubkey = value;
				SetDirty("Ownerpubkey");
			}
		}




		[SoapElement(ElementName="UnixTime")]
		[XmlElement(ElementName="UnixTime")]
		public long gxTpr_Unixtime
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Unixtime; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Unixtime = value;
				SetDirty("Unixtime");
			}
		}




		[SoapElement(ElementName="Secret")]
		[XmlElement(ElementName="Secret")]
		public string gxTpr_Secret
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Secret; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Secret = value;
				SetDirty("Secret");
			}
		}




		[SoapElement(ElementName="PrivateKey")]
		[XmlElement(ElementName="PrivateKey")]
		public string gxTpr_Privatekey
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Privatekey; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Privatekey = value;
				SetDirty("Privatekey");
			}
		}




		[SoapElement(ElementName="MemberPubKeys" )]
		[XmlArray(ElementName="MemberPubKeys"  )]
		[XmlArrayItemAttribute(ElementName="Item" , IsNullable=false )]
		public GxSimpleCollection<string> gxTpr_Memberpubkeys_GxSimpleCollection
		{
			get {
				if ( gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys == null )
				{
					gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = new GxSimpleCollection<string>( );
				}
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys;
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N = false;
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = value;
			}
		}

		[XmlIgnore]
		public GxSimpleCollection<string> gxTpr_Memberpubkeys
		{
			get {
				if ( gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys == null )
				{
					gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = new GxSimpleCollection<string>();
				}
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N = false;
				SetDirty("Memberpubkeys");
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys ;
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N = false;
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = value;
				SetDirty("Memberpubkeys");
			}
		}

		public void gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_SetNull()
		{
			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N = true;
			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = null;
		}

		public bool gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_IsNull()
		{
			return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys == null;
		}
		public bool ShouldSerializegxTpr_Memberpubkeys_GxSimpleCollection_Json()
		{
			return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys != null && gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys.Count > 0;

		}


		[SoapElement(ElementName="Sequence")]
		[XmlElement(ElementName="Sequence")]
		public int gxTpr_Sequence
		{
			get {
				return gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Sequence; 
			}
			set {
				gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Sequence = value;
				SetDirty("Sequence");
			}
		}



		public override bool ShouldSerializeSdtJson()
		{
			return true;
		}



		#endregion

		#region Static Type Properties

		[XmlIgnore]
		private static GXTypeInfo _typeProps;
		protected override GXTypeInfo TypeInfo { get { return _typeProps; } set { _typeProps = value; } }

		#endregion

		#region Initialization

		public void initialize( )
		{
			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Txhex = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Ownerpubkey = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Secret = "";
			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Privatekey = "";

			gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N = true;


			return  ;
		}



		#endregion

		#region Declaration

		protected string gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Txhex;
		 

		protected int gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Vout;
		 

		protected string gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Ownerpubkey;
		 

		protected long gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Unixtime;
		 

		protected string gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Secret;
		 

		protected string gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Privatekey;
		 
		protected bool gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys_N;
		protected GxSimpleCollection<string> gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Memberpubkeys = null;  

		protected int gxTv_SdtTimeVaultSpendInputs_TimeVaultSpendInput_Sequence;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("wrapped")]
	[DataContract(Name=@"TimeVaultSpendInput", Namespace="distributedcryptography")]
	public class SdtTimeVaultSpendInputs_TimeVaultSpendInput_RESTInterface : GxGenericCollectionItem<SdtTimeVaultSpendInputs_TimeVaultSpendInput>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtTimeVaultSpendInputs_TimeVaultSpendInput_RESTInterface( ) : base()
		{	
		}

		public SdtTimeVaultSpendInputs_TimeVaultSpendInput_RESTInterface( SdtTimeVaultSpendInputs_TimeVaultSpendInput psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("TxHex")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="TxHex", Order=0)]
		public  string gxTpr_Txhex
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Txhex);

			}
			set { 
				 sdt.gxTpr_Txhex = value;
			}
		}

		[JsonPropertyName("Vout")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="Vout", Order=1)]
		public  string gxTpr_Vout
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Vout, 9, 0));

			}
			set { 
				sdt.gxTpr_Vout = (int) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("OwnerPubKey")]
		[JsonPropertyOrder(2)]
		[DataMember(Name="OwnerPubKey", Order=2)]
		public  string gxTpr_Ownerpubkey
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Ownerpubkey);

			}
			set { 
				 sdt.gxTpr_Ownerpubkey = value;
			}
		}

		[JsonPropertyName("UnixTime")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="UnixTime", Order=3)]
		public  string gxTpr_Unixtime
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Unixtime, 10, 0));

			}
			set { 
				sdt.gxTpr_Unixtime = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("Secret")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="Secret", Order=4)]
		public  string gxTpr_Secret
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Secret);

			}
			set { 
				 sdt.gxTpr_Secret = value;
			}
		}

		[JsonPropertyName("PrivateKey")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="PrivateKey", Order=5)]
		public  string gxTpr_Privatekey
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Privatekey);

			}
			set { 
				 sdt.gxTpr_Privatekey = value;
			}
		}

		[JsonPropertyName("MemberPubKeys")]
		[JsonPropertyOrder(6)]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		[DataMember(Name="MemberPubKeys", Order=6, EmitDefaultValue=false)]
		public  GxSimpleCollection<string> gxTpr_Memberpubkeys
		{
			get { 
				if (sdt.ShouldSerializegxTpr_Memberpubkeys_GxSimpleCollection_Json())
					return sdt.gxTpr_Memberpubkeys;
				else
					return null;

			}
			set { 
				sdt.gxTpr_Memberpubkeys = value ;
			}
		}

		[JsonPropertyName("Sequence")]
		[JsonPropertyOrder(7)]
		[DataMember(Name="Sequence", Order=7)]
		public  string gxTpr_Sequence
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Sequence, 9, 0));

			}
			set { 
				sdt.gxTpr_Sequence = (int) NumberUtil.Val( value, ".");
			}
		}


		#endregion
		[JsonIgnore]
		public SdtTimeVaultSpendInputs_TimeVaultSpendInput sdt
		{
			get { 
				return (SdtTimeVaultSpendInputs_TimeVaultSpendInput)Sdt;
			}
			set {
				Sdt = value;
			}
		}

		[OnDeserializing]
		void checkSdt( StreamingContext ctx )
		{
			if ( sdt == null )
			{
				sdt = new SdtTimeVaultSpendInputs_TimeVaultSpendInput() ;
			}
		}
	}
	#endregion
}