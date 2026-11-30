/*
				   File: type_SdtWalletSpendRecipient
			Description: WalletSpendRecipient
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
	[XmlRoot(ElementName="WalletSpendRecipient")]
	[XmlType(TypeName="WalletSpendRecipient" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtWalletSpendRecipient : GxUserType
	{
		public SdtWalletSpendRecipient( )
		{
			/* Constructor for serialization */
			gxTv_SdtWalletSpendRecipient_Address = "";


		}

		public SdtWalletSpendRecipient(IGxContext context)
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
			AddObjectProperty("Address", gxTpr_Address, false);


			AddObjectProperty("AmountBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Amountbtc, 16, 8)), false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="Address")]
		[XmlElement(ElementName="Address")]
		public string gxTpr_Address
		{
			get {
				return gxTv_SdtWalletSpendRecipient_Address; 
			}
			set {
				gxTv_SdtWalletSpendRecipient_Address = value;
				SetDirty("Address");
			}
		}



		[SoapElement(ElementName="AmountBtc")]
		[XmlElement(ElementName="AmountBtc")]
		public string gxTpr_Amountbtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendRecipient_Amountbtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendRecipient_Amountbtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Amountbtc
		{
			get {
				return gxTv_SdtWalletSpendRecipient_Amountbtc; 
			}
			set {
				gxTv_SdtWalletSpendRecipient_Amountbtc = value;
				SetDirty("Amountbtc");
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
			gxTv_SdtWalletSpendRecipient_Address = "";

			return  ;
		}



		#endregion

		#region Declaration

		protected string gxTv_SdtWalletSpendRecipient_Address;
		 

		protected decimal gxTv_SdtWalletSpendRecipient_Amountbtc;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("default")]
	[DataContract(Name=@"WalletSpendRecipient", Namespace="distributedcryptography")]
	public class SdtWalletSpendRecipient_RESTInterface : GxGenericCollectionItem<SdtWalletSpendRecipient>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtWalletSpendRecipient_RESTInterface( ) : base()
		{	
		}

		public SdtWalletSpendRecipient_RESTInterface( SdtWalletSpendRecipient psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("Address")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="Address", Order=0)]
		public  string gxTpr_Address
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Address);

			}
			set { 
				 sdt.gxTpr_Address = value;
			}
		}

		[JsonPropertyName("AmountBtc")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="AmountBtc", Order=1)]
		public  string gxTpr_Amountbtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Amountbtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Amountbtc =  NumberUtil.Val( value, ".");
			}
		}


		#endregion
		[JsonIgnore]
		public SdtWalletSpendRecipient sdt
		{
			get { 
				return (SdtWalletSpendRecipient)Sdt;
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
				sdt = new SdtWalletSpendRecipient() ;
			}
		}
	}
	#endregion
}