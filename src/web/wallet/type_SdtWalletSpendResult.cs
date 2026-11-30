/*
				   File: type_SdtWalletSpendResult
			Description: WalletSpendResult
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
	[XmlRoot(ElementName="WalletSpendResult")]
	[XmlType(TypeName="WalletSpendResult" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtWalletSpendResult : GxUserType
	{
		public SdtWalletSpendResult( )
		{
			/* Constructor for serialization */
			gxTv_SdtWalletSpendResult_Error = "";

			gxTv_SdtWalletSpendResult_Plan = "";

			gxTv_SdtWalletSpendResult_Hextransaction = "";

			gxTv_SdtWalletSpendResult_Txid = "";

			gxTv_SdtWalletSpendResult_Replacestxid = "";


		}

		public SdtWalletSpendResult(IGxContext context)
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
			AddObjectProperty("success", gxTpr_Success, false);


			AddObjectProperty("error", gxTpr_Error, false);


			AddObjectProperty("plan", gxTpr_Plan, false);


			AddObjectProperty("virtualSize", gxTpr_Virtualsize, false);


			AddObjectProperty("feeBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Feebtc, 16, 8)), false);


			AddObjectProperty("feeRateSatVb", gxTpr_Feeratesatvb, false);


			AddObjectProperty("changeOutput", gxTpr_Changeoutput, false);


			AddObjectProperty("hexTransaction", gxTpr_Hextransaction, false);


			AddObjectProperty("txId", gxTpr_Txid, false);


			AddObjectProperty("replacesTxId", gxTpr_Replacestxid, false);


			AddObjectProperty("originalFeeBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Originalfeebtc, 16, 8)), false);


			AddObjectProperty("originalFeeRateSatVb", gxTpr_Originalfeeratesatvb, false);


			AddObjectProperty("minimumFeeBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Minimumfeebtc, 16, 8)), false);


			AddObjectProperty("decreasedPaymentBtc", StringUtil.LTrim( StringUtil.Str( (decimal)gxTpr_Decreasedpaymentbtc, 16, 8)), false);


			AddObjectProperty("replaceable", gxTpr_Replaceable, false);


			AddObjectProperty("lockTime", gxTpr_Locktime, false);

			if (gxTv_SdtWalletSpendResult_Inputs != null)
			{
				AddObjectProperty("inputs", gxTv_SdtWalletSpendResult_Inputs, false);
			}
			if (gxTv_SdtWalletSpendResult_Outputs != null)
			{
				AddObjectProperty("outputs", gxTv_SdtWalletSpendResult_Outputs, false);
			}
			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="success")]
		[XmlElement(ElementName="success")]
		public bool gxTpr_Success
		{
			get {
				return gxTv_SdtWalletSpendResult_Success; 
			}
			set {
				gxTv_SdtWalletSpendResult_Success = value;
				SetDirty("Success");
			}
		}




		[SoapElement(ElementName="error")]
		[XmlElement(ElementName="error")]
		public string gxTpr_Error
		{
			get {
				return gxTv_SdtWalletSpendResult_Error; 
			}
			set {
				gxTv_SdtWalletSpendResult_Error = value;
				SetDirty("Error");
			}
		}




		[SoapElement(ElementName="plan")]
		[XmlElement(ElementName="plan")]
		public string gxTpr_Plan
		{
			get {
				return gxTv_SdtWalletSpendResult_Plan; 
			}
			set {
				gxTv_SdtWalletSpendResult_Plan = value;
				SetDirty("Plan");
			}
		}




		[SoapElement(ElementName="virtualSize")]
		[XmlElement(ElementName="virtualSize")]
		public long gxTpr_Virtualsize
		{
			get {
				return gxTv_SdtWalletSpendResult_Virtualsize; 
			}
			set {
				gxTv_SdtWalletSpendResult_Virtualsize = value;
				SetDirty("Virtualsize");
			}
		}



		[SoapElement(ElementName="feeBtc")]
		[XmlElement(ElementName="feeBtc")]
		public string gxTpr_Feebtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Feebtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Feebtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Feebtc
		{
			get {
				return gxTv_SdtWalletSpendResult_Feebtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_Feebtc = value;
				SetDirty("Feebtc");
			}
		}



		[SoapElement(ElementName="feeRateSatVb")]
		[XmlElement(ElementName="feeRateSatVb")]
		public string gxTpr_Feeratesatvb_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Feeratesatvb, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Feeratesatvb = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Feeratesatvb
		{
			get {
				return gxTv_SdtWalletSpendResult_Feeratesatvb; 
			}
			set {
				gxTv_SdtWalletSpendResult_Feeratesatvb = value;
				SetDirty("Feeratesatvb");
			}
		}




		[SoapElement(ElementName="changeOutput")]
		[XmlElement(ElementName="changeOutput")]
		public long gxTpr_Changeoutput
		{
			get {
				return gxTv_SdtWalletSpendResult_Changeoutput; 
			}
			set {
				gxTv_SdtWalletSpendResult_Changeoutput = value;
				SetDirty("Changeoutput");
			}
		}




		[SoapElement(ElementName="hexTransaction")]
		[XmlElement(ElementName="hexTransaction")]
		public string gxTpr_Hextransaction
		{
			get {
				return gxTv_SdtWalletSpendResult_Hextransaction; 
			}
			set {
				gxTv_SdtWalletSpendResult_Hextransaction = value;
				SetDirty("Hextransaction");
			}
		}




		[SoapElement(ElementName="txId")]
		[XmlElement(ElementName="txId")]
		public string gxTpr_Txid
		{
			get {
				return gxTv_SdtWalletSpendResult_Txid; 
			}
			set {
				gxTv_SdtWalletSpendResult_Txid = value;
				SetDirty("Txid");
			}
		}




		[SoapElement(ElementName="replacesTxId")]
		[XmlElement(ElementName="replacesTxId")]
		public string gxTpr_Replacestxid
		{
			get {
				return gxTv_SdtWalletSpendResult_Replacestxid; 
			}
			set {
				gxTv_SdtWalletSpendResult_Replacestxid = value;
				SetDirty("Replacestxid");
			}
		}



		[SoapElement(ElementName="originalFeeBtc")]
		[XmlElement(ElementName="originalFeeBtc")]
		public string gxTpr_Originalfeebtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Originalfeebtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Originalfeebtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Originalfeebtc
		{
			get {
				return gxTv_SdtWalletSpendResult_Originalfeebtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_Originalfeebtc = value;
				SetDirty("Originalfeebtc");
			}
		}



		[SoapElement(ElementName="originalFeeRateSatVb")]
		[XmlElement(ElementName="originalFeeRateSatVb")]
		public string gxTpr_Originalfeeratesatvb_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Originalfeeratesatvb, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Originalfeeratesatvb = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Originalfeeratesatvb
		{
			get {
				return gxTv_SdtWalletSpendResult_Originalfeeratesatvb; 
			}
			set {
				gxTv_SdtWalletSpendResult_Originalfeeratesatvb = value;
				SetDirty("Originalfeeratesatvb");
			}
		}



		[SoapElement(ElementName="minimumFeeBtc")]
		[XmlElement(ElementName="minimumFeeBtc")]
		public string gxTpr_Minimumfeebtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Minimumfeebtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Minimumfeebtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Minimumfeebtc
		{
			get {
				return gxTv_SdtWalletSpendResult_Minimumfeebtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_Minimumfeebtc = value;
				SetDirty("Minimumfeebtc");
			}
		}



		[SoapElement(ElementName="decreasedPaymentBtc")]
		[XmlElement(ElementName="decreasedPaymentBtc")]
		public string gxTpr_Decreasedpaymentbtc_double
		{
			get {
				return Convert.ToString(gxTv_SdtWalletSpendResult_Decreasedpaymentbtc, System.Globalization.CultureInfo.InvariantCulture);
			}
			set {
				gxTv_SdtWalletSpendResult_Decreasedpaymentbtc = NumberUtil.Val(value);
			}
		}
		[XmlIgnore]
		public decimal gxTpr_Decreasedpaymentbtc
		{
			get {
				return gxTv_SdtWalletSpendResult_Decreasedpaymentbtc; 
			}
			set {
				gxTv_SdtWalletSpendResult_Decreasedpaymentbtc = value;
				SetDirty("Decreasedpaymentbtc");
			}
		}




		[SoapElement(ElementName="replaceable")]
		[XmlElement(ElementName="replaceable")]
		public bool gxTpr_Replaceable
		{
			get {
				return gxTv_SdtWalletSpendResult_Replaceable; 
			}
			set {
				gxTv_SdtWalletSpendResult_Replaceable = value;
				SetDirty("Replaceable");
			}
		}




		[SoapElement(ElementName="lockTime")]
		[XmlElement(ElementName="lockTime")]
		public long gxTpr_Locktime
		{
			get {
				return gxTv_SdtWalletSpendResult_Locktime; 
			}
			set {
				gxTv_SdtWalletSpendResult_Locktime = value;
				SetDirty("Locktime");
			}
		}




		[SoapElement(ElementName="inputs" )]
		[XmlArray(ElementName="inputs"  )]
		[XmlArrayItemAttribute(ElementName="inputsItem" , IsNullable=false )]
		public GXBaseCollection<SdtWalletSpendResult_inputsItem> gxTpr_Inputs
		{
			get {
				if ( gxTv_SdtWalletSpendResult_Inputs == null )
				{
					gxTv_SdtWalletSpendResult_Inputs = new GXBaseCollection<SdtWalletSpendResult_inputsItem>( context, "WalletSpendResult.inputsItem", "");
				}
				SetDirty("Inputs");
				return gxTv_SdtWalletSpendResult_Inputs;
			}
			set {
				gxTv_SdtWalletSpendResult_Inputs_N = false;
				gxTv_SdtWalletSpendResult_Inputs = value;
				SetDirty("Inputs");
			}
		}

		public void gxTv_SdtWalletSpendResult_Inputs_SetNull()
		{
			gxTv_SdtWalletSpendResult_Inputs_N = true;
			gxTv_SdtWalletSpendResult_Inputs = null;
		}

		public bool gxTv_SdtWalletSpendResult_Inputs_IsNull()
		{
			return gxTv_SdtWalletSpendResult_Inputs == null;
		}
		public bool ShouldSerializegxTpr_Inputs_GxSimpleCollection_Json()
		{
			return gxTv_SdtWalletSpendResult_Inputs != null && gxTv_SdtWalletSpendResult_Inputs.Count > 0;

		}



		[SoapElement(ElementName="outputs" )]
		[XmlArray(ElementName="outputs"  )]
		[XmlArrayItemAttribute(ElementName="outputsItem" , IsNullable=false )]
		public GXBaseCollection<SdtWalletSpendResult_outputsItem> gxTpr_Outputs
		{
			get {
				if ( gxTv_SdtWalletSpendResult_Outputs == null )
				{
					gxTv_SdtWalletSpendResult_Outputs = new GXBaseCollection<SdtWalletSpendResult_outputsItem>( context, "WalletSpendResult.outputsItem", "");
				}
				SetDirty("Outputs");
				return gxTv_SdtWalletSpendResult_Outputs;
			}
			set {
				gxTv_SdtWalletSpendResult_Outputs_N = false;
				gxTv_SdtWalletSpendResult_Outputs = value;
				SetDirty("Outputs");
			}
		}

		public void gxTv_SdtWalletSpendResult_Outputs_SetNull()
		{
			gxTv_SdtWalletSpendResult_Outputs_N = true;
			gxTv_SdtWalletSpendResult_Outputs = null;
		}

		public bool gxTv_SdtWalletSpendResult_Outputs_IsNull()
		{
			return gxTv_SdtWalletSpendResult_Outputs == null;
		}
		public bool ShouldSerializegxTpr_Outputs_GxSimpleCollection_Json()
		{
			return gxTv_SdtWalletSpendResult_Outputs != null && gxTv_SdtWalletSpendResult_Outputs.Count > 0;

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
			gxTv_SdtWalletSpendResult_Error = "";
			gxTv_SdtWalletSpendResult_Plan = "";




			gxTv_SdtWalletSpendResult_Hextransaction = "";
			gxTv_SdtWalletSpendResult_Txid = "";
			gxTv_SdtWalletSpendResult_Replacestxid = "";







			gxTv_SdtWalletSpendResult_Inputs_N = true;


			gxTv_SdtWalletSpendResult_Outputs_N = true;

			return  ;
		}



		#endregion

		#region Declaration

		protected bool gxTv_SdtWalletSpendResult_Success;
		 

		protected string gxTv_SdtWalletSpendResult_Error;
		 

		protected string gxTv_SdtWalletSpendResult_Plan;
		 

		protected long gxTv_SdtWalletSpendResult_Virtualsize;
		 

		protected decimal gxTv_SdtWalletSpendResult_Feebtc;
		 

		protected decimal gxTv_SdtWalletSpendResult_Feeratesatvb;
		 

		protected long gxTv_SdtWalletSpendResult_Changeoutput;
		 

		protected string gxTv_SdtWalletSpendResult_Hextransaction;
		 

		protected string gxTv_SdtWalletSpendResult_Txid;
		 

		protected string gxTv_SdtWalletSpendResult_Replacestxid;
		 

		protected decimal gxTv_SdtWalletSpendResult_Originalfeebtc;
		 

		protected decimal gxTv_SdtWalletSpendResult_Originalfeeratesatvb;
		 

		protected decimal gxTv_SdtWalletSpendResult_Minimumfeebtc;
		 

		protected decimal gxTv_SdtWalletSpendResult_Decreasedpaymentbtc;
		 

		protected bool gxTv_SdtWalletSpendResult_Replaceable;
		 

		protected long gxTv_SdtWalletSpendResult_Locktime;
		 
		protected bool gxTv_SdtWalletSpendResult_Inputs_N;
		protected GXBaseCollection<SdtWalletSpendResult_inputsItem> gxTv_SdtWalletSpendResult_Inputs = null; 

		protected bool gxTv_SdtWalletSpendResult_Outputs_N;
		protected GXBaseCollection<SdtWalletSpendResult_outputsItem> gxTv_SdtWalletSpendResult_Outputs = null; 



		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("default")]
	[DataContract(Name=@"WalletSpendResult", Namespace="distributedcryptography")]
	public class SdtWalletSpendResult_RESTInterface : GxGenericCollectionItem<SdtWalletSpendResult>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtWalletSpendResult_RESTInterface( ) : base()
		{	
		}

		public SdtWalletSpendResult_RESTInterface( SdtWalletSpendResult psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("success")]
		[JsonPropertyOrder(0)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="success", Order=0)]
		public bool gxTpr_Success
		{
			get { 
				return sdt.gxTpr_Success;

			}
			set { 
				sdt.gxTpr_Success = value;
			}
		}

		[JsonPropertyName("error")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="error", Order=1)]
		public  string gxTpr_Error
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Error);

			}
			set { 
				 sdt.gxTpr_Error = value;
			}
		}

		[JsonPropertyName("plan")]
		[JsonPropertyOrder(2)]
		[DataMember(Name="plan", Order=2)]
		public  string gxTpr_Plan
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Plan);

			}
			set { 
				 sdt.gxTpr_Plan = value;
			}
		}

		[JsonPropertyName("virtualSize")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="virtualSize", Order=3)]
		public  string gxTpr_Virtualsize
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Virtualsize, 10, 0));

			}
			set { 
				sdt.gxTpr_Virtualsize = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("feeBtc")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="feeBtc", Order=4)]
		public  string gxTpr_Feebtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Feebtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Feebtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("feeRateSatVb")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="feeRateSatVb", Order=5)]
		public  string gxTpr_Feeratesatvb
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Feeratesatvb, 12, 2));

			}
			set { 
				sdt.gxTpr_Feeratesatvb =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("changeOutput")]
		[JsonPropertyOrder(6)]
		[DataMember(Name="changeOutput", Order=6)]
		public  string gxTpr_Changeoutput
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Changeoutput, 10, 0));

			}
			set { 
				sdt.gxTpr_Changeoutput = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("hexTransaction")]
		[JsonPropertyOrder(7)]
		[DataMember(Name="hexTransaction", Order=7)]
		public  string gxTpr_Hextransaction
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Hextransaction);

			}
			set { 
				 sdt.gxTpr_Hextransaction = value;
			}
		}

		[JsonPropertyName("txId")]
		[JsonPropertyOrder(8)]
		[DataMember(Name="txId", Order=8)]
		public  string gxTpr_Txid
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Txid);

			}
			set { 
				 sdt.gxTpr_Txid = value;
			}
		}

		[JsonPropertyName("replacesTxId")]
		[JsonPropertyOrder(9)]
		[DataMember(Name="replacesTxId", Order=9)]
		public  string gxTpr_Replacestxid
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Replacestxid);

			}
			set { 
				 sdt.gxTpr_Replacestxid = value;
			}
		}

		[JsonPropertyName("originalFeeBtc")]
		[JsonPropertyOrder(10)]
		[DataMember(Name="originalFeeBtc", Order=10)]
		public  string gxTpr_Originalfeebtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Originalfeebtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Originalfeebtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("originalFeeRateSatVb")]
		[JsonPropertyOrder(11)]
		[DataMember(Name="originalFeeRateSatVb", Order=11)]
		public  string gxTpr_Originalfeeratesatvb
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Originalfeeratesatvb, 12, 2));

			}
			set { 
				sdt.gxTpr_Originalfeeratesatvb =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("minimumFeeBtc")]
		[JsonPropertyOrder(12)]
		[DataMember(Name="minimumFeeBtc", Order=12)]
		public  string gxTpr_Minimumfeebtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Minimumfeebtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Minimumfeebtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("decreasedPaymentBtc")]
		[JsonPropertyOrder(13)]
		[DataMember(Name="decreasedPaymentBtc", Order=13)]
		public  string gxTpr_Decreasedpaymentbtc
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str(  sdt.gxTpr_Decreasedpaymentbtc, 16, 8));

			}
			set { 
				sdt.gxTpr_Decreasedpaymentbtc =  NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("replaceable")]
		[JsonPropertyOrder(14)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="replaceable", Order=14)]
		public bool gxTpr_Replaceable
		{
			get { 
				return sdt.gxTpr_Replaceable;

			}
			set { 
				sdt.gxTpr_Replaceable = value;
			}
		}

		[JsonPropertyName("lockTime")]
		[JsonPropertyOrder(15)]
		[DataMember(Name="lockTime", Order=15)]
		public  string gxTpr_Locktime
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Locktime, 10, 0));

			}
			set { 
				sdt.gxTpr_Locktime = (long) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("inputs")]
		[JsonPropertyOrder(16)]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		[DataMember(Name="inputs", Order=16, EmitDefaultValue=false)]
		public GxGenericCollection<SdtWalletSpendResult_inputsItem_RESTInterface> gxTpr_Inputs
		{
			get {
				if (sdt.ShouldSerializegxTpr_Inputs_GxSimpleCollection_Json())
					return new GxGenericCollection<SdtWalletSpendResult_inputsItem_RESTInterface>(sdt.gxTpr_Inputs);
				else
					return null;

			}
			set {
				value.LoadCollection(sdt.gxTpr_Inputs);
			}
		}

		[JsonPropertyName("outputs")]
		[JsonPropertyOrder(17)]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		[DataMember(Name="outputs", Order=17, EmitDefaultValue=false)]
		public GxGenericCollection<SdtWalletSpendResult_outputsItem_RESTInterface> gxTpr_Outputs
		{
			get {
				if (sdt.ShouldSerializegxTpr_Outputs_GxSimpleCollection_Json())
					return new GxGenericCollection<SdtWalletSpendResult_outputsItem_RESTInterface>(sdt.gxTpr_Outputs);
				else
					return null;

			}
			set {
				value.LoadCollection(sdt.gxTpr_Outputs);
			}
		}


		#endregion
		[JsonIgnore]
		public SdtWalletSpendResult sdt
		{
			get { 
				return (SdtWalletSpendResult)Sdt;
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
				sdt = new SdtWalletSpendResult() ;
			}
		}
	}
	#endregion
}