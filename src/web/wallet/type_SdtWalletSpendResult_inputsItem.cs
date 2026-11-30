/*
				   File: type_SdtWalletSpendResult_inputsItem
			Description: inputs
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
	[XmlRoot(ElementName="WalletSpendResult.inputsItem")]
	[XmlType(TypeName="WalletSpendResult.inputsItem" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtWalletSpendResult_inputsItem : GxUserType
	{
		public SdtWalletSpendResult_inputsItem( )
		{
			/* Constructor for serialization */
			gxTv_SdtWalletSpendResult_inputsItem_Txid = "";


		}

		public SdtWalletSpendResult_inputsItem(IGxContext context)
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
			AddObjectProperty("txId", gxTpr_Txid, false);


			AddObjectProperty("vout", gxTpr_Vout, false);


			AddObjectProperty("amountBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Amountbtc, 16, 8)), false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="txId")]
		[XmlElement(ElementName="txId")]
		public string gxTpr_Txid
		{
			get {
				return gxTv_SdtWalletSpendResult_inputsItem_Txid; 
			}
			set {
				gxTv_SdtWalletSpendResult_inputsItem_Txid = value;
				SetDirty("Txid");
			}
		}




		[SoapElement(ElementName="vout")]
		[XmlElement(ElementName="vout")]
		public long gxTpr_Vout
		{
			get {
				return gxTv_SdtWalletSpendResult_inputsItem_Vout; 
			}
			set {
				gxTv_SdtWalletSpendResult_inputsItem_Vout = value;
				SetDirty("Vout");
			}
		}



		[SoapElement(ElementName="amountBtc")]
		[XmlElement(ElementName="amountBtc")]
		public string gxTpr_Amountbtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_inputsItem_Amountbtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_inputsItem_Amountbtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Amountbtc
		{
			get {
				return gxTv_SdtWalletSpendResult_inputsItem_Amountbtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_inputsItem_Amountbtc = value;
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
			gxTv_SdtWalletSpendResult_inputsItem_Txid = "";


			return  ;
		}



		#endregion

		#region Declaration

		protected string gxTv_SdtWalletSpendResult_inputsItem_Txid;
		 

		protected long gxTv_SdtWalletSpendResult_inputsItem_Vout;
		 

		protected decimal gxTv_SdtWalletSpendResult_inputsItem_Amountbtc;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("wrapped")]
	[DataContract(Name=@"WalletSpendResult.inputsItem", Namespace="distributedcryptography")]
	public class SdtWalletSpendResult_inputsItem_RESTInterface : GxGenericCollectionItem<SdtWalletSpendResult_inputsItem>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtWalletSpendResult_inputsItem_RESTInterface( ) : base()
		{	
		}

		public SdtWalletSpendResult_inputsItem_RESTInterface( SdtWalletSpendResult_inputsItem psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("txId")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="txId", Order=0)]
		public  string gxTpr_Txid
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Txid);

			}
			set { 
				 sdt.gxTpr_Txid = value;
			}
		}

		[JsonPropertyName("vout")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="vout", Order=1)]
		public  string gxTpr_Vout
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Vout, 10, 0));

			}
			set { 
				sdt.gxTpr_Vout = (long) NumberUtil.Val( value, ".");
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


		#endregion
		[JsonIgnore]
		public SdtWalletSpendResult_inputsItem sdt
		{
			get { 
				return (SdtWalletSpendResult_inputsItem)Sdt;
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
				sdt = new SdtWalletSpendResult_inputsItem() ;
			}
		}
	}
	#endregion
}