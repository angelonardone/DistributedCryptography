/*
				   File: type_SdtWalletSpendResult_outputsItem
			Description: outputs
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

namespace GeneXus.Programs.wallet
{
	[XmlRoot(ElementName="WalletSpendResult.outputsItem")]
	[XmlType(TypeName="WalletSpendResult.outputsItem" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtWalletSpendResult_outputsItem : GxUserType
	{
		public SdtWalletSpendResult_outputsItem( )
		{
			/* Constructor for serialization */
			gxTv_SdtWalletSpendResult_outputsItem_Address = "";

			gxTv_SdtWalletSpendResult_outputsItem_Kind = "";

			gxTv_SdtWalletSpendResult_outputsItem_Text = "";

			gxTv_SdtWalletSpendResult_outputsItem_Hex = "";

		}

		public SdtWalletSpendResult_outputsItem(IGxContext context)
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
			AddObjectProperty("n", gxTpr_N, false);


			AddObjectProperty("address", gxTpr_Address, false);


			AddObjectProperty("amountBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Amountbtc, 16, 8)), false);


			AddObjectProperty("kind", gxTpr_Kind, false);


			AddObjectProperty("text", gxTpr_Text, false);


			AddObjectProperty("hex", gxTpr_Hex, false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="n")]
		[XmlElement(ElementName="n")]
		public long gxTpr_N
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_N; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_N = value;
				SetDirty("N");
			}
		}




		[SoapElement(ElementName="address")]
		[XmlElement(ElementName="address")]
		public string gxTpr_Address
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_Address; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Address = value;
				SetDirty("Address");
			}
		}



		[SoapElement(ElementName="amountBtc")]
		[XmlElement(ElementName="amountBtc")]
		public string gxTpr_Amountbtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_outputsItem_Amountbtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Amountbtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Amountbtc
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_Amountbtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Amountbtc = value;
				SetDirty("Amountbtc");
			}
		}




		[SoapElement(ElementName="kind")]
		[XmlElement(ElementName="kind")]
		public string gxTpr_Kind
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_Kind; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Kind = value;
				SetDirty("Kind");
			}
		}




		[SoapElement(ElementName="text")]
		[XmlElement(ElementName="text")]
		public string gxTpr_Text
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_Text; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Text = value;
				SetDirty("Text");
			}
		}




		[SoapElement(ElementName="hex")]
		[XmlElement(ElementName="hex")]
		public string gxTpr_Hex
		{
			get {
				return gxTv_SdtWalletSpendResult_outputsItem_Hex; 
			}
			set {
				gxTv_SdtWalletSpendResult_outputsItem_Hex = value;
				SetDirty("Hex");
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
			gxTv_SdtWalletSpendResult_outputsItem_Address = "";

			gxTv_SdtWalletSpendResult_outputsItem_Kind = "";
			gxTv_SdtWalletSpendResult_outputsItem_Text = "";
			gxTv_SdtWalletSpendResult_outputsItem_Hex = "";
			return  ;
		}



		#endregion

		#region Declaration

		protected long gxTv_SdtWalletSpendResult_outputsItem_N;
		 

		protected string gxTv_SdtWalletSpendResult_outputsItem_Address;
		 

		protected decimal gxTv_SdtWalletSpendResult_outputsItem_Amountbtc;
		 

		protected string gxTv_SdtWalletSpendResult_outputsItem_Kind;
		 

		protected string gxTv_SdtWalletSpendResult_outputsItem_Text;
		 

		protected string gxTv_SdtWalletSpendResult_outputsItem_Hex;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("wrapped")]
	[DataContract(Name=@"WalletSpendResult.outputsItem", Namespace="distributedcryptography")]
	public class SdtWalletSpendResult_outputsItem_RESTInterface : GxGenericCollectionItem<SdtWalletSpendResult_outputsItem>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtWalletSpendResult_outputsItem_RESTInterface( ) : base()
		{	
		}

		public SdtWalletSpendResult_outputsItem_RESTInterface( SdtWalletSpendResult_outputsItem psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("n")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="n", Order=0)]
		public  string gxTpr_N
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_N, 10, 0));

			}
			set { 
				sdt.gxTpr_N = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("address")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="address", Order=1)]
		public  string gxTpr_Address
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Address);

			}
			set { 
				 sdt.gxTpr_Address = value;
			}
		}

		[JsonPropertyName("amountBtc")]
		[JsonPropertyOrder(2)]
		[DataMember(Name="amountBtc", Order=2)]
		public  string gxTpr_Amountbtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Amountbtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Amountbtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("kind")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="kind", Order=3)]
		public  string gxTpr_Kind
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Kind);

			}
			set { 
				 sdt.gxTpr_Kind = value;
			}
		}

		[JsonPropertyName("text")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="text", Order=4)]
		public  string gxTpr_Text
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Text);

			}
			set { 
				 sdt.gxTpr_Text = value;
			}
		}

		[JsonPropertyName("hex")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="hex", Order=5)]
		public  string gxTpr_Hex
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Hex);

			}
			set { 
				 sdt.gxTpr_Hex = value;
			}
		}


		#endregion
		[JsonIgnore]
		public SdtWalletSpendResult_outputsItem sdt
		{
			get { 
				return (SdtWalletSpendResult_outputsItem)Sdt;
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
				sdt = new SdtWalletSpendResult_outputsItem() ;
			}
		}
	}
	#endregion
}