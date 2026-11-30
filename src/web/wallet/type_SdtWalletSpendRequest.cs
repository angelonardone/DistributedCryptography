/*
				   File: type_SdtWalletSpendRequest
			Description: WalletSpendRequest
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
	[XmlRoot(ElementName="WalletSpendRequest")]
	[XmlType(TypeName="WalletSpendRequest" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtWalletSpendRequest : GxUserType
	{
		public SdtWalletSpendRequest( )
		{
			/* Constructor for serialization */
			gxTv_SdtWalletSpendRequest_Network = "";

			gxTv_SdtWalletSpendRequest_Opreturntext = "";

			gxTv_SdtWalletSpendRequest_Opreturnhex = "";

			gxTv_SdtWalletSpendRequest_Changeaddress = "";

			gxTv_SdtWalletSpendRequest_Originaltxhex = "";

			gxTv_SdtWalletSpendRequest_Canceladdress = "";


		}

		public SdtWalletSpendRequest(IGxContext context)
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
			AddObjectProperty("Network", gxTpr_Network, false);


			AddObjectProperty("SendAll", gxTpr_Sendall, false);


			AddObjectProperty("OpReturnText", gxTpr_Opreturntext, false);


			AddObjectProperty("OpReturnHex", gxTpr_Opreturnhex, false);


			AddObjectProperty("ChangeAddress", gxTpr_Changeaddress, false);


			AddObjectProperty("ChangeChain", gxTpr_Changechain, false);


			AddObjectProperty("ChangeIndex", gxTpr_Changeindex, false);


			AddObjectProperty("FeeBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Feebtc, 16, 8)), false);


			AddObjectProperty("FeeRateSatVb", gxTpr_Feeratesatvb, false);


			AddObjectProperty("LockTime", gxTpr_Locktime, false);


			AddObjectProperty("OriginalTxHex", gxTpr_Originaltxhex, false);


			AddObjectProperty("Cancel", gxTpr_Cancel, false);


			AddObjectProperty("CancelAddress", gxTpr_Canceladdress, false);


			AddObjectProperty("CancelChain", gxTpr_Cancelchain, false);


			AddObjectProperty("CancelIndex", gxTpr_Cancelindex, false);


			AddObjectProperty("AllowDecreasePayment", gxTpr_Allowdecreasepayment, false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="Network")]
		[XmlElement(ElementName="Network")]
		public string gxTpr_Network
		{
			get {
				return gxTv_SdtWalletSpendRequest_Network; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Network = value;
				SetDirty("Network");
			}
		}




		[SoapElement(ElementName="SendAll")]
		[XmlElement(ElementName="SendAll")]
		public bool gxTpr_Sendall
		{
			get {
				return gxTv_SdtWalletSpendRequest_Sendall; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Sendall = value;
				SetDirty("Sendall");
			}
		}




		[SoapElement(ElementName="OpReturnText")]
		[XmlElement(ElementName="OpReturnText")]
		public string gxTpr_Opreturntext
		{
			get {
				return gxTv_SdtWalletSpendRequest_Opreturntext; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Opreturntext = value;
				SetDirty("Opreturntext");
			}
		}




		[SoapElement(ElementName="OpReturnHex")]
		[XmlElement(ElementName="OpReturnHex")]
		public string gxTpr_Opreturnhex
		{
			get {
				return gxTv_SdtWalletSpendRequest_Opreturnhex; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Opreturnhex = value;
				SetDirty("Opreturnhex");
			}
		}




		[SoapElement(ElementName="ChangeAddress")]
		[XmlElement(ElementName="ChangeAddress")]
		public string gxTpr_Changeaddress
		{
			get {
				return gxTv_SdtWalletSpendRequest_Changeaddress; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Changeaddress = value;
				SetDirty("Changeaddress");
			}
		}




		[SoapElement(ElementName="ChangeChain")]
		[XmlElement(ElementName="ChangeChain")]
		public long gxTpr_Changechain
		{
			get {
				return gxTv_SdtWalletSpendRequest_Changechain; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Changechain = value;
				SetDirty("Changechain");
			}
		}




		[SoapElement(ElementName="ChangeIndex")]
		[XmlElement(ElementName="ChangeIndex")]
		public long gxTpr_Changeindex
		{
			get {
				return gxTv_SdtWalletSpendRequest_Changeindex; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Changeindex = value;
				SetDirty("Changeindex");
			}
		}



		[SoapElement(ElementName="FeeBtc")]
		[XmlElement(ElementName="FeeBtc")]
		public string gxTpr_Feebtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendRequest_Feebtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendRequest_Feebtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Feebtc
		{
			get {
				return gxTv_SdtWalletSpendRequest_Feebtc; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Feebtc = value;
				SetDirty("Feebtc");
			}
		}



		[SoapElement(ElementName="FeeRateSatVb")]
		[XmlElement(ElementName="FeeRateSatVb")]
		public string gxTpr_Feeratesatvb_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendRequest_Feeratesatvb, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendRequest_Feeratesatvb = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Feeratesatvb
		{
			get {
				return gxTv_SdtWalletSpendRequest_Feeratesatvb; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Feeratesatvb = value;
				SetDirty("Feeratesatvb");
			}
		}




		[SoapElement(ElementName="LockTime")]
		[XmlElement(ElementName="LockTime")]
		public long gxTpr_Locktime
		{
			get {
				return gxTv_SdtWalletSpendRequest_Locktime; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Locktime = value;
				SetDirty("Locktime");
			}
		}




		[SoapElement(ElementName="OriginalTxHex")]
		[XmlElement(ElementName="OriginalTxHex")]
		public string gxTpr_Originaltxhex
		{
			get {
				return gxTv_SdtWalletSpendRequest_Originaltxhex; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Originaltxhex = value;
				SetDirty("Originaltxhex");
			}
		}




		[SoapElement(ElementName="Cancel")]
		[XmlElement(ElementName="Cancel")]
		public bool gxTpr_Cancel
		{
			get {
				return gxTv_SdtWalletSpendRequest_Cancel; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Cancel = value;
				SetDirty("Cancel");
			}
		}




		[SoapElement(ElementName="CancelAddress")]
		[XmlElement(ElementName="CancelAddress")]
		public string gxTpr_Canceladdress
		{
			get {
				return gxTv_SdtWalletSpendRequest_Canceladdress; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Canceladdress = value;
				SetDirty("Canceladdress");
			}
		}




		[SoapElement(ElementName="CancelChain")]
		[XmlElement(ElementName="CancelChain")]
		public long gxTpr_Cancelchain
		{
			get {
				return gxTv_SdtWalletSpendRequest_Cancelchain; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Cancelchain = value;
				SetDirty("Cancelchain");
			}
		}




		[SoapElement(ElementName="CancelIndex")]
		[XmlElement(ElementName="CancelIndex")]
		public long gxTpr_Cancelindex
		{
			get {
				return gxTv_SdtWalletSpendRequest_Cancelindex; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Cancelindex = value;
				SetDirty("Cancelindex");
			}
		}




		[SoapElement(ElementName="AllowDecreasePayment")]
		[XmlElement(ElementName="AllowDecreasePayment")]
		public bool gxTpr_Allowdecreasepayment
		{
			get {
				return gxTv_SdtWalletSpendRequest_Allowdecreasepayment; 
			}
			set {
				gxTv_SdtWalletSpendRequest_Allowdecreasepayment = value;
				SetDirty("Allowdecreasepayment");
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
			gxTv_SdtWalletSpendRequest_Network = "";

			gxTv_SdtWalletSpendRequest_Opreturntext = "";
			gxTv_SdtWalletSpendRequest_Opreturnhex = "";
			gxTv_SdtWalletSpendRequest_Changeaddress = "";





			gxTv_SdtWalletSpendRequest_Originaltxhex = "";

			gxTv_SdtWalletSpendRequest_Canceladdress = "";



			return  ;
		}



		#endregion

		#region Declaration

		protected string gxTv_SdtWalletSpendRequest_Network;
		 

		protected bool gxTv_SdtWalletSpendRequest_Sendall;
		 

		protected string gxTv_SdtWalletSpendRequest_Opreturntext;
		 

		protected string gxTv_SdtWalletSpendRequest_Opreturnhex;
		 

		protected string gxTv_SdtWalletSpendRequest_Changeaddress;
		 

		protected long gxTv_SdtWalletSpendRequest_Changechain;
		 

		protected long gxTv_SdtWalletSpendRequest_Changeindex;
		 

		protected decimal gxTv_SdtWalletSpendRequest_Feebtc;
		 

		protected decimal gxTv_SdtWalletSpendRequest_Feeratesatvb;
		 

		protected long gxTv_SdtWalletSpendRequest_Locktime;
		 

		protected string gxTv_SdtWalletSpendRequest_Originaltxhex;
		 

		protected bool gxTv_SdtWalletSpendRequest_Cancel;
		 

		protected string gxTv_SdtWalletSpendRequest_Canceladdress;
		 

		protected long gxTv_SdtWalletSpendRequest_Cancelchain;
		 

		protected long gxTv_SdtWalletSpendRequest_Cancelindex;
		 

		protected bool gxTv_SdtWalletSpendRequest_Allowdecreasepayment;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("default")]
	[DataContract(Name=@"WalletSpendRequest", Namespace="distributedcryptography")]
	public class SdtWalletSpendRequest_RESTInterface : GxGenericCollectionItem<SdtWalletSpendRequest>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtWalletSpendRequest_RESTInterface( ) : base()
		{	
		}

		public SdtWalletSpendRequest_RESTInterface( SdtWalletSpendRequest psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("Network")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="Network", Order=0)]
		public  string gxTpr_Network
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Network);

			}
			set { 
				 sdt.gxTpr_Network = value;
			}
		}

		[JsonPropertyName("SendAll")]
		[JsonPropertyOrder(1)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="SendAll", Order=1)]
		public bool gxTpr_Sendall
		{
			get { 
				return sdt.gxTpr_Sendall;

			}
			set { 
				sdt.gxTpr_Sendall = value;
			}
		}

		[JsonPropertyName("OpReturnText")]
		[JsonPropertyOrder(2)]
		[DataMember(Name="OpReturnText", Order=2)]
		public  string gxTpr_Opreturntext
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Opreturntext);

			}
			set { 
				 sdt.gxTpr_Opreturntext = value;
			}
		}

		[JsonPropertyName("OpReturnHex")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="OpReturnHex", Order=3)]
		public  string gxTpr_Opreturnhex
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Opreturnhex);

			}
			set { 
				 sdt.gxTpr_Opreturnhex = value;
			}
		}

		[JsonPropertyName("ChangeAddress")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="ChangeAddress", Order=4)]
		public  string gxTpr_Changeaddress
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Changeaddress);

			}
			set { 
				 sdt.gxTpr_Changeaddress = value;
			}
		}

		[JsonPropertyName("ChangeChain")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="ChangeChain", Order=5)]
		public  string gxTpr_Changechain
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Changechain, 10, 0));

			}
			set { 
				sdt.gxTpr_Changechain = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("ChangeIndex")]
		[JsonPropertyOrder(6)]
		[DataMember(Name="ChangeIndex", Order=6)]
		public  string gxTpr_Changeindex
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Changeindex, 10, 0));

			}
			set { 
				sdt.gxTpr_Changeindex = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("FeeBtc")]
		[JsonPropertyOrder(7)]
		[DataMember(Name="FeeBtc", Order=7)]
		public  string gxTpr_Feebtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Feebtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Feebtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("FeeRateSatVb")]
		[JsonPropertyOrder(8)]
		[DataMember(Name="FeeRateSatVb", Order=8)]
		public  string gxTpr_Feeratesatvb
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Feeratesatvb, 12, 2));

			}
			set { 
				sdt.gxTpr_Feeratesatvb =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("LockTime")]
		[JsonPropertyOrder(9)]
		[DataMember(Name="LockTime", Order=9)]
		public  string gxTpr_Locktime
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Locktime, 10, 0));

			}
			set { 
				sdt.gxTpr_Locktime = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("OriginalTxHex")]
		[JsonPropertyOrder(10)]
		[DataMember(Name="OriginalTxHex", Order=10)]
		public  string gxTpr_Originaltxhex
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Originaltxhex);

			}
			set { 
				 sdt.gxTpr_Originaltxhex = value;
			}
		}

		[JsonPropertyName("Cancel")]
		[JsonPropertyOrder(11)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="Cancel", Order=11)]
		public bool gxTpr_Cancel
		{
			get { 
				return sdt.gxTpr_Cancel;

			}
			set { 
				sdt.gxTpr_Cancel = value;
			}
		}

		[JsonPropertyName("CancelAddress")]
		[JsonPropertyOrder(12)]
		[DataMember(Name="CancelAddress", Order=12)]
		public  string gxTpr_Canceladdress
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Canceladdress);

			}
			set { 
				 sdt.gxTpr_Canceladdress = value;
			}
		}

		[JsonPropertyName("CancelChain")]
		[JsonPropertyOrder(13)]
		[DataMember(Name="CancelChain", Order=13)]
		public  string gxTpr_Cancelchain
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Cancelchain, 10, 0));

			}
			set { 
				sdt.gxTpr_Cancelchain = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("CancelIndex")]
		[JsonPropertyOrder(14)]
		[DataMember(Name="CancelIndex", Order=14)]
		public  string gxTpr_Cancelindex
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Cancelindex, 10, 0));

			}
			set { 
				sdt.gxTpr_Cancelindex = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("AllowDecreasePayment")]
		[JsonPropertyOrder(15)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="AllowDecreasePayment", Order=15)]
		public bool gxTpr_Allowdecreasepayment
		{
			get { 
				return sdt.gxTpr_Allowdecreasepayment;

			}
			set { 
				sdt.gxTpr_Allowdecreasepayment = value;
			}
		}


		#endregion
		[JsonIgnore]
		public SdtWalletSpendRequest sdt
		{
			get { 
				return (SdtWalletSpendRequest)Sdt;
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
				sdt = new SdtWalletSpendRequest() ;
			}
		}
	}
	#endregion
}