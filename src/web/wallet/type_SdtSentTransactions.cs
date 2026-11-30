/*
				   File: type_SdtSentTransactions
			Description: SentTransactions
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
	[XmlRoot(ElementName="SentTransactions")]
	[XmlType(TypeName="SentTransactions" , Namespace="distributedcryptography" )]
	[Serializable]
	public class SdtSentTransactions : GxUserType
	{
		public SdtSentTransactions( )
		{
			/* Constructor for serialization */
		}

		public SdtSentTransactions(IGxContext context)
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
			if (gxTv_SdtSentTransactions_Transaction != null)
			{
				AddObjectProperty("Transaction", gxTv_SdtSentTransactions_Transaction, false);
			}
			return;
		}
		#endregion

		#region Properties

		[SoapElement(ElementName="Transaction" )]
		[XmlArray(ElementName="Transaction"  )]
		[XmlArrayItemAttribute(ElementName="TransactionItem" , IsNullable=false )]
		public GXBaseCollection<SdtSentTransactions_TransactionItem> gxTpr_Transaction
		{
			get {
				if ( gxTv_SdtSentTransactions_Transaction == null )
				{
					gxTv_SdtSentTransactions_Transaction = new GXBaseCollection<SdtSentTransactions_TransactionItem>( context, "SentTransactions.TransactionItem", "");
				}
				SetDirty("Transaction");
				return gxTv_SdtSentTransactions_Transaction;
			}
			set {
				gxTv_SdtSentTransactions_Transaction_N = false;
				gxTv_SdtSentTransactions_Transaction = value;
				SetDirty("Transaction");
			}
		}

		public void gxTv_SdtSentTransactions_Transaction_SetNull()
		{
			gxTv_SdtSentTransactions_Transaction_N = true;
			gxTv_SdtSentTransactions_Transaction = null;
		}

		public bool gxTv_SdtSentTransactions_Transaction_IsNull()
		{
			return gxTv_SdtSentTransactions_Transaction == null;
		}
		public bool ShouldSerializegxTpr_Transaction_GxSimpleCollection_Json()
		{
			return gxTv_SdtSentTransactions_Transaction != null && gxTv_SdtSentTransactions_Transaction.Count > 0;

		}


		public override bool ShouldSerializeSdtJson()
		{
			return (
				ShouldSerializegxTpr_Transaction_GxSimpleCollection_Json() || 
				false);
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
			gxTv_SdtSentTransactions_Transaction_N = true;

			return  ;
		}



		#endregion

		#region Declaration

		protected bool gxTv_SdtSentTransactions_Transaction_N;
		protected GXBaseCollection<SdtSentTransactions_TransactionItem> gxTv_SdtSentTransactions_Transaction = null; 



		#endregion
	}
	#region Rest interface
	[GxJsonSerialization("default")]
	[DataContract(Name=@"SentTransactions", Namespace="distributedcryptography")]
	public class SdtSentTransactions_RESTInterface : GxGenericCollectionItem<SdtSentTransactions>, System.Web.SessionState.IRequiresSessionState
	{
		public SdtSentTransactions_RESTInterface( ) : base()
		{	
		}

		public SdtSentTransactions_RESTInterface( SdtSentTransactions psdt ) : base(psdt)
		{	
		}

		#region Rest Properties
		[JsonPropertyName("Transaction")]
		[JsonPropertyOrder(0)]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		[DataMember(Name="Transaction", Order=0, EmitDefaultValue=false)]
		public GxGenericCollection<SdtSentTransactions_TransactionItem_RESTInterface> gxTpr_Transaction
		{
			get {
				if (sdt.ShouldSerializegxTpr_Transaction_GxSimpleCollection_Json())
					return new GxGenericCollection<SdtSentTransactions_TransactionItem_RESTInterface>(sdt.gxTpr_Transaction);
				else
					return null;

			}
			set {
				value.LoadCollection(sdt.gxTpr_Transaction);
			}
		}


		#endregion
		[JsonIgnore]
		public SdtSentTransactions sdt
		{
			get { 
				return (SdtSentTransactions)Sdt;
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
				sdt = new SdtSentTransactions() ;
			}
		}
	}
	#endregion
}