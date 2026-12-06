/*
				   File: type_SdtHSMconfigSDT
			Description: HSMconfigSDT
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

namespace GeneXus.Programs.hsm
{
	[XmlRoot(ElementName="HSMconfigSDT")]
	[XmlType(TypeName="HSMconfigSDT" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtHSMconfigSDT : GxUserType
	{
		public SdtHSMconfigSDT( )
		{
			/* Constructor for serialization */
			gxTv_SdtHSMconfigSDT_Apikey = "";

			gxTv_SdtHSMconfigSDT_Decryptonlygenerations = "";

			gxTv_SdtHSMconfigSDT_Findpubkey = "";

			gxTv_SdtHSMconfigSDT_Findresult = "";


		}

		public SdtHSMconfigSDT(IGxContext context)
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
			AddObjectProperty("isActive", gxTpr_Isactive, false);


			AddObjectProperty("apiKey", gxTpr_Apikey, false);


			AddObjectProperty("requireHmac", gxTpr_Requirehmac, false);


			AddObjectProperty("generation", gxTpr_Generation, false);


			AddObjectProperty("decryptOnlyGenerations", gxTpr_Decryptonlygenerations, false);


			AddObjectProperty("findIndex", gxTpr_Findindex, false);


			AddObjectProperty("findPubKey", gxTpr_Findpubkey, false);


			AddObjectProperty("findResult", gxTpr_Findresult, false);


			AddObjectProperty("onRuby", gxTpr_Onruby, false);

			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="isActive")]
		[XmlElement(ElementName="isActive")]
		public bool gxTpr_Isactive
		{
			get {
				return gxTv_SdtHSMconfigSDT_Isactive; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Isactive = value;
				SetDirty("Isactive");
			}
		}




		[SoapElement(ElementName="apiKey")]
		[XmlElement(ElementName="apiKey")]
		public string gxTpr_Apikey
		{
			get {
				return gxTv_SdtHSMconfigSDT_Apikey; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Apikey = value;
				SetDirty("Apikey");
			}
		}




		[SoapElement(ElementName="requireHmac")]
		[XmlElement(ElementName="requireHmac")]
		public bool gxTpr_Requirehmac
		{
			get {
				return gxTv_SdtHSMconfigSDT_Requirehmac; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Requirehmac = value;
				SetDirty("Requirehmac");
			}
		}




		[SoapElement(ElementName="generation")]
		[XmlElement(ElementName="generation")]
		public int gxTpr_Generation
		{
			get {
				return gxTv_SdtHSMconfigSDT_Generation; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Generation = value;
				SetDirty("Generation");
			}
		}




		[SoapElement(ElementName="decryptOnlyGenerations")]
		[XmlElement(ElementName="decryptOnlyGenerations")]
		public string gxTpr_Decryptonlygenerations
		{
			get {
				return gxTv_SdtHSMconfigSDT_Decryptonlygenerations; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Decryptonlygenerations = value;
				SetDirty("Decryptonlygenerations");
			}
		}




		[SoapElement(ElementName="findIndex")]
		[XmlElement(ElementName="findIndex")]
		public int gxTpr_Findindex
		{
			get {
				return gxTv_SdtHSMconfigSDT_Findindex; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Findindex = value;
				SetDirty("Findindex");
			}
		}




		[SoapElement(ElementName="findPubKey")]
		[XmlElement(ElementName="findPubKey")]
		public string gxTpr_Findpubkey
		{
			get {
				return gxTv_SdtHSMconfigSDT_Findpubkey; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Findpubkey = value;
				SetDirty("Findpubkey");
			}
		}




		[SoapElement(ElementName="findResult")]
		[XmlElement(ElementName="findResult")]
		public string gxTpr_Findresult
		{
			get {
				return gxTv_SdtHSMconfigSDT_Findresult; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Findresult = value;
				SetDirty("Findresult");
			}
		}




		[SoapElement(ElementName="onRuby")]
		[XmlElement(ElementName="onRuby")]
		public bool gxTpr_Onruby
		{
			get {
				return gxTv_SdtHSMconfigSDT_Onruby; 
			}
			set {
				gxTv_SdtHSMconfigSDT_Onruby = value;
				SetDirty("Onruby");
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
			gxTv_SdtHSMconfigSDT_Apikey = "";


			gxTv_SdtHSMconfigSDT_Decryptonlygenerations = "";

			gxTv_SdtHSMconfigSDT_Findpubkey = "";
			gxTv_SdtHSMconfigSDT_Findresult = "";

			return  ;
		}



		#endregion

		#region Declaration

		protected bool gxTv_SdtHSMconfigSDT_Isactive;
		 

		protected string gxTv_SdtHSMconfigSDT_Apikey;
		 

		protected bool gxTv_SdtHSMconfigSDT_Requirehmac;
		 

		protected int gxTv_SdtHSMconfigSDT_Generation;
		 

		protected string gxTv_SdtHSMconfigSDT_Decryptonlygenerations;
		 

		protected int gxTv_SdtHSMconfigSDT_Findindex;
		 

		protected string gxTv_SdtHSMconfigSDT_Findpubkey;
		 

		protected string gxTv_SdtHSMconfigSDT_Findresult;
		 

		protected bool gxTv_SdtHSMconfigSDT_Onruby;
		 


		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("default")]
	[DataContract(Name=@"HSMconfigSDT", Namespace="distributedcryptography")]
	public class SdtHSMconfigSDT_RESTInterface : GxGenericCollectionItem<SdtHSMconfigSDT>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtHSMconfigSDT_RESTInterface( ) : base()
		{	
		}

		public SdtHSMconfigSDT_RESTInterface( SdtHSMconfigSDT psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("isActive")]
		[JsonPropertyOrder(0)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="isActive", Order=0)]
		public bool gxTpr_Isactive
		{
			get { 
				return sdt.gxTpr_Isactive;

			}
			set { 
				sdt.gxTpr_Isactive = value;
			}
		}

		[JsonPropertyName("apiKey")]
		[JsonPropertyOrder(1)]
		[DataMember(Name="apiKey", Order=1)]
		public  string gxTpr_Apikey
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Apikey);

			}
			set { 
				 sdt.gxTpr_Apikey = value;
			}
		}

		[JsonPropertyName("requireHmac")]
		[JsonPropertyOrder(2)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="requireHmac", Order=2)]
		public bool gxTpr_Requirehmac
		{
			get { 
				return sdt.gxTpr_Requirehmac;

			}
			set { 
				sdt.gxTpr_Requirehmac = value;
			}
		}

		[JsonPropertyName("generation")]
		[JsonPropertyOrder(3)]
		[DataMember(Name="generation", Order=3)]
		public  string gxTpr_Generation
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Generation, 7, 0));

			}
			set { 
				sdt.gxTpr_Generation = (int) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("decryptOnlyGenerations")]
		[JsonPropertyOrder(4)]
		[DataMember(Name="decryptOnlyGenerations", Order=4)]
		public  string gxTpr_Decryptonlygenerations
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Decryptonlygenerations);

			}
			set { 
				 sdt.gxTpr_Decryptonlygenerations = value;
			}
		}

		[JsonPropertyName("findIndex")]
		[JsonPropertyOrder(5)]
		[DataMember(Name="findIndex", Order=5)]
		public  string gxTpr_Findindex
		{
			get { 
				return StringUtil.LTrim( StringUtil.Str( (decimal) sdt.gxTpr_Findindex, 9, 0));

			}
			set { 
				sdt.gxTpr_Findindex = (int) NumberUtil.Val( value, ".");
			}
		}

		[JsonPropertyName("findPubKey")]
		[JsonPropertyOrder(6)]
		[DataMember(Name="findPubKey", Order=6)]
		public  string gxTpr_Findpubkey
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Findpubkey);

			}
			set { 
				 sdt.gxTpr_Findpubkey = value;
			}
		}

		[JsonPropertyName("findResult")]
		[JsonPropertyOrder(7)]
		[DataMember(Name="findResult", Order=7)]
		public  string gxTpr_Findresult
		{
			get { 
				return StringUtil.RTrim( sdt.gxTpr_Findresult);

			}
			set { 
				 sdt.gxTpr_Findresult = value;
			}
		}

		[JsonPropertyName("onRuby")]
		[JsonPropertyOrder(8)]
		[JsonConverter(typeof(BoolStringJsonConverter))]
		[DataMember(Name="onRuby", Order=8)]
		public bool gxTpr_Onruby
		{
			get { 
				return sdt.gxTpr_Onruby;

			}
			set { 
				sdt.gxTpr_Onruby = value;
			}
		}


		#endregion
		[JsonIgnore]
		public SdtHSMconfigSDT sdt
		{
			get { 
				return (SdtHSMconfigSDT)Sdt;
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
				sdt = new SdtHSMconfigSDT() ;
			}
		}
	}
	#endregion
}