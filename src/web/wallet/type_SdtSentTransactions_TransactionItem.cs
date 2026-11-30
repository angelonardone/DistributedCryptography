/*
				   File: type_SdtSentTransactions_TransactionItem
			Description: Transaction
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
	[XmlRoot(ElementName="SentTransactions.TransactionItem")]
	[XmlType(TypeName="SentTransactions.TransactionItem" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtSentTransactions_TransactionItem : GxUserType
	{
		public SdtSentTransactions_TransactionItem( )
		{
			/* Constructor for serialization */
			gxTv_SdtSentTransactions_TransactionItem_Transactionid = "";

			gxTv_SdtSentTransactions_TransactionItem_Hex = "";

			gxTv_SdtSentTransactions_TransactionItem_Datetime = (DateTime)(DateTime.MinValue);

			gxTv_SdtSentTransactions_TransactionItem_Kind = "";

			gxTv_SdtSentTransactions_TransactionItem_Replaces = "";

			gxTv_SdtSentTransactions_TransactionItem_Replacedby = "";

		}

		public SdtSentTransactions_TransactionItem(IGxContext context)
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
			AddObjectProperty("TransactionId", gxTpr_Transactionid, false);


			AddObjectProperty("Hex", gxTpr_Hex, false);


			datetime_STZ = gxTpr_Datetime;
			sDateCnv = "";
			sNumToPad = StringUtil.Trim(StringUtil.Str((decimal)(DateTimeUtil.Year(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("0000", 1, 4-StringUtil.Len( sNumToPad)) + sNumToPad;
			sDateCnv = sDateCnv + "-";
			sNumToPad = StringUtil.Trim( StringUtil.Str((decimal)(DateTimeUtil.Month(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("00", 1, 2-StringUtil.Len(sNumToPad)) + sNumToPad;
			sDateCnv = sDateCnv + "-";
			sNumToPad = StringUtil.Trim(StringUtil.Str((decimal)(DateTimeUtil.Day(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("00", 1, 2-StringUtil.Len(sNumToPad)) + sNumToPad;
			sDateCnv = sDateCnv + "T";
			sNumToPad = StringUtil.Trim(StringUtil.Str((decimal)(DateTimeUtil.Hour(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("00", 1, 2-StringUtil.Len(sNumToPad)) + sNumToPad;
			sDateCnv = sDateCnv + ":";
			sNumToPad = StringUtil.Trim(StringUtil.Str((decimal)(DateTimeUtil.Minute(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("00", 1, 2-StringUtil.Len(sNumToPad)) + sNumToPad;
			sDateCnv = sDateCnv + ":";
			sNumToPad = StringUtil.Trim(StringUtil.Str((decimal)(DateTimeUtil.Second(datetime_STZ)), 10, 0));
			sDateCnv = sDateCnv + StringUtil.Substring("00", 1, 2-StringUtil.Len(sNumToPad)) + sNumToPad;
			AddObjectProperty("datetime", sDateCnv, false);



			AddObjectProperty("Kind", gxTpr_Kind, false);


			AddObjectProperty("Replaces", gxTpr_Replaces, false);


			AddObjectProperty("ReplacedBy", gxTpr_Replacedby, false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="TransactionId")]
		[XmlElement(ElementName="TransactionId")]
		public string gxTpr_Transactionid
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Transactionid; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Transactionid = value;
				SetDirty("Transactionid");
			}
		}




		[SoapElement(ElementName="Hex")]
		[XmlElement(ElementName="Hex")]
		public string gxTpr_Hex
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Hex; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Hex = value;
				SetDirty("Hex");
			}
		}



		[SoapElement(ElementName="datetime")]
		[XmlElement(ElementName="datetime" , IsNullable=true)]
		public string gxTpr_Datetime_Nullable
		{
			get {
				if ( gxTv_SdtSentTransactions_TransactionItem_Datetime == DateTime.MinValue)
					return null;
				return new GxDatetimeString(gxTv_SdtSentTransactions_TransactionItem_Datetime).value ;
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Datetime = DateTimeUtil.CToD2(value);
			}
		}

		[XmlIgnore]
		public DateTime gxTpr_Datetime
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Datetime; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Datetime = value;
				SetDirty("Datetime");
			}
		}



		[SoapElement(ElementName="Kind")]
		[XmlElement(ElementName="Kind")]
		public string gxTpr_Kind
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Kind; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Kind = value;
				SetDirty("Kind");
			}
		}




		[SoapElement(ElementName="Replaces")]
		[XmlElement(ElementName="Replaces")]
		public string gxTpr_Replaces
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Replaces; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Replaces = value;
				SetDirty("Replaces");
			}
		}




		[SoapElement(ElementName="ReplacedBy")]
		[XmlElement(ElementName="ReplacedBy")]
		public string gxTpr_Replacedby
		{
			get {
				return gxTv_SdtSentTransactions_TransactionItem_Replacedby; 
			}
			set {
				gxTv_SdtSentTransactions_TransactionItem_Replacedby = value;
				SetDirty("Replacedby");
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
			gxTv_SdtSentTransactions_TransactionItem_Transactionid = "";
			gxTv_SdtSentTransactions_TransactionItem_Hex = "";
			gxTv_SdtSentTransactions_TransactionItem_Datetime = (DateTime)(DateTime.MinValue);
			gxTv_SdtSentTransactions_TransactionItem_Kind = "";
			gxTv_SdtSentTransactions_TransactionItem_Replaces = "";
			gxTv_SdtSentTransactions_TransactionItem_Replacedby = "";
			datetime_STZ = (DateTime)(DateTime.MinValue);
			sDateCnv = "";
			sNumToPad = "";
			return  ;
		}



		#endregion

		#region Declaration

		protected string sDateCnv ;
		protected string sNumToPad ;
		protected DateTime datetime_STZ ;

		protected string gxTv_SdtSentTransactions_TransactionItem_Transactionid;
		 

		protected string gxTv_SdtSentTransactions_TransactionItem_Hex;
		 

		protected DateTime gxTv_SdtSentTransactions_TransactionItem_Datetime;
		 

		protected string gxTv_SdtSentTransactions_TransactionItem_Kind;
		 

		protected string gxTv_SdtSentTransactions_TransactionItem_Replaces;
		 

		protected string gxTv_SdtSentTransactions_TransactionItem_Replacedby;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("wrapped")]
	[DataContract(Name=@"SentTransactions.TransactionItem", Namespace="distributedcryptography")]
	public class SdtSentTransactions_TransactionItem_RESTInterface : GxGenericCollectionItem<SdtSentTransactions_TransactionItem>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtSentTransactions_TransactionItem_RESTInterface( ) : base()
		{	
		}

		public SdtSentTransactions_TransactionItem_RESTInterface( SdtSentTransactions_TransactionItem psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("TransactionId")]
		[JsonPropertyOrder(0)]
		[DataMember(Name="TransactionId", Order=0)]
		public  string gxTpr_Transactionid
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Transactionid);

			}
			set { 
				 sdt.gxTpr_Transactionid = value;
			}
		}

		[JsonPropertyName("Hex")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="Hex", Order=1)]
		public  string gxTpr_Hex
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Hex);

			}
			set { 
				 sdt.gxTpr_Hex = value;
			}
		}

		[JsonPropertyName("datetime")]
		[JsonPropertyOrder(2)]
		[DataMember(Name="datetime", Order=2)]
		public  string gxTpr_Datetime
		{
			get { 
				return DateTimeUtil.TToC2( sdt.gxTpr_Datetime,context);

			}
			set { 
				sdt.gxTpr_Datetime = DateTimeUtil.CToT2(value,context);
			}
		}

		[JsonPropertyName("Kind")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="Kind", Order=3)]
		public  string gxTpr_Kind
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Kind);

			}
			set { 
				 sdt.gxTpr_Kind = value;
			}
		}

		[JsonPropertyName("Replaces")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="Replaces", Order=4)]
		public  string gxTpr_Replaces
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Replaces);

			}
			set { 
				 sdt.gxTpr_Replaces = value;
			}
		}

		[JsonPropertyName("ReplacedBy")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="ReplacedBy", Order=5)]
		public  string gxTpr_Replacedby
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Replacedby);

			}
			set { 
				 sdt.gxTpr_Replacedby = value;
			}
		}


		#endregion
		[JsonIgnore]
		public SdtSentTransactions_TransactionItem sdt
		{
			get { 
				return (SdtSentTransactions_TransactionItem)Sdt;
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
				sdt = new SdtSentTransactions_TransactionItem() ;
			}
		}
	}
	#endregion
}