using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.sudodb {
   public class removetransaction : GXProcedure
   {
      public removetransaction( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public removetransaction( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionId ,
                           out string aP1_error )
      {
         this.AV18transactionId = aP0_transactionId;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP1_error=this.AV11error;
      }

      public string executeUdp( string aP0_transactionId )
      {
         execute(aP0_transactionId, out aP1_error);
         return AV11error ;
      }

      public void executeSubmit( string aP0_transactionId ,
                                 out string aP1_error )
      {
         this.AV18transactionId = aP0_transactionId;
         this.AV11error = "" ;
         SubmitImpl();
         aP1_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV19transactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "DBTrransaction.db", out  AV11error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         AV10DBvOUTs.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "DBvOUT.db", out  AV11error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         AV9DBvINs.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "DBvIN.db", out  AV11error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         AV8changed = false;
         AV20GXV1 = 1;
         while ( AV20GXV1 <= AV19transactions.Count )
         {
            AV17oneTransaction = ((GeneXus.Programs.sudodb.SdtTransaction)AV19transactions.Item(AV20GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV17oneTransaction.gxTpr_Transactionid), StringUtil.Trim( AV18transactionId)) == 0 )
            {
               AV8changed = true;
            }
            else
            {
               AV12keptTransactions.Add(AV17oneTransaction, 0);
            }
            AV20GXV1 = (int)(AV20GXV1+1);
         }
         AV21GXV2 = 1;
         while ( AV21GXV2 <= AV10DBvOUTs.Count )
         {
            AV16oneDBvOUT = ((GeneXus.Programs.sudodb.SdtvOUT)AV10DBvOUTs.Item(AV21GXV2));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV16oneDBvOUT.gxTpr_Transactionid), StringUtil.Trim( AV18transactionId)) == 0 )
            {
               AV8changed = true;
            }
            else
            {
               AV14keptvOUTs.Add(AV16oneDBvOUT, 0);
            }
            AV21GXV2 = (int)(AV21GXV2+1);
         }
         AV22GXV3 = 1;
         while ( AV22GXV3 <= AV9DBvINs.Count )
         {
            AV15oneDBvIN = ((GeneXus.Programs.sudodb.SdtvIN)AV9DBvINs.Item(AV22GXV3));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV15oneDBvIN.gxTpr_Transactionid), StringUtil.Trim( AV18transactionId)) == 0 )
            {
               AV8changed = true;
            }
            else
            {
               AV13keptvINs.Add(AV15oneDBvIN, 0);
            }
            AV22GXV3 = (int)(AV22GXV3+1);
         }
         if ( AV8changed )
         {
            GXt_char1 = AV11error;
            new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "DBTrransaction.db",  AV12keptTransactions.ToJSonString(false), out  GXt_char1) ;
            AV11error = GXt_char1;
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
            {
               GXt_char1 = AV11error;
               new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "DBvOUT.db",  AV14keptvOUTs.ToJSonString(false), out  GXt_char1) ;
               AV11error = GXt_char1;
            }
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
            {
               GXt_char1 = AV11error;
               new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "DBvIN.db",  AV13keptvINs.ToJSonString(false), out  GXt_char1) ;
               AV11error = GXt_char1;
            }
         }
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV11error = "";
         AV19transactions = new GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction>( context, "Transaction", "distributedcryptography");
         AV10DBvOUTs = new GXBaseCollection<GeneXus.Programs.sudodb.SdtvOUT>( context, "vOUT", "distributedcryptography");
         AV9DBvINs = new GXBaseCollection<GeneXus.Programs.sudodb.SdtvIN>( context, "vIN", "distributedcryptography");
         AV17oneTransaction = new GeneXus.Programs.sudodb.SdtTransaction(context);
         AV12keptTransactions = new GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction>( context, "Transaction", "distributedcryptography");
         AV16oneDBvOUT = new GeneXus.Programs.sudodb.SdtvOUT(context);
         AV14keptvOUTs = new GXBaseCollection<GeneXus.Programs.sudodb.SdtvOUT>( context, "vOUT", "distributedcryptography");
         AV15oneDBvIN = new GeneXus.Programs.sudodb.SdtvIN(context);
         AV13keptvINs = new GXBaseCollection<GeneXus.Programs.sudodb.SdtvIN>( context, "vIN", "distributedcryptography");
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV20GXV1 ;
      private int AV21GXV2 ;
      private int AV22GXV3 ;
      private string AV18transactionId ;
      private string AV11error ;
      private string GXt_char1 ;
      private bool AV8changed ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction> AV19transactions ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtvOUT> AV10DBvOUTs ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtvIN> AV9DBvINs ;
      private GeneXus.Programs.sudodb.SdtTransaction AV17oneTransaction ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtTransaction> AV12keptTransactions ;
      private GeneXus.Programs.sudodb.SdtvOUT AV16oneDBvOUT ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtvOUT> AV14keptvOUTs ;
      private GeneXus.Programs.sudodb.SdtvIN AV15oneDBvIN ;
      private GXBaseCollection<GeneXus.Programs.sudodb.SdtvIN> AV13keptvINs ;
      private string aP1_error ;
   }

}
