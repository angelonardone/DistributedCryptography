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
namespace GeneXus.Programs.wallet {
   public class walletspendjson : GXProcedure
   {
      public walletspendjson( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public walletspendjson( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( GeneXus.Programs.wallet.SdtWalletSpendRequest aP0_request ,
                           GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs ,
                           GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> aP2_recipients ,
                           GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP3_extraInputs ,
                           GxSimpleCollection<long> aP4_changeOutputs ,
                           out string aP5_json )
      {
         this.AV13request = aP0_request;
         this.AV10inputs = aP1_inputs;
         this.AV12recipients = aP2_recipients;
         this.AV9extraInputs = aP3_extraInputs;
         this.AV8changeOutputs = aP4_changeOutputs;
         this.AV11json = "" ;
         initialize();
         ExecuteImpl();
         aP5_json=this.AV11json;
      }

      public string executeUdp( GeneXus.Programs.wallet.SdtWalletSpendRequest aP0_request ,
                                GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs ,
                                GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> aP2_recipients ,
                                GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP3_extraInputs ,
                                GxSimpleCollection<long> aP4_changeOutputs )
      {
         execute(aP0_request, aP1_inputs, aP2_recipients, aP3_extraInputs, aP4_changeOutputs, out aP5_json);
         return AV11json ;
      }

      public void executeSubmit( GeneXus.Programs.wallet.SdtWalletSpendRequest aP0_request ,
                                 GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP1_inputs ,
                                 GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> aP2_recipients ,
                                 GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> aP3_extraInputs ,
                                 GxSimpleCollection<long> aP4_changeOutputs ,
                                 out string aP5_json )
      {
         this.AV13request = aP0_request;
         this.AV10inputs = aP1_inputs;
         this.AV12recipients = aP2_recipients;
         this.AV9extraInputs = aP3_extraInputs;
         this.AV8changeOutputs = aP4_changeOutputs;
         this.AV11json = "" ;
         SubmitImpl();
         aP5_json=this.AV11json;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV11json = AV13request.ToJSonString(false, true);
         AV11json = StringUtil.Trim( AV11json);
         AV11json = StringUtil.Substring( AV11json, 1, StringUtil.Len( AV11json)-1);
         AV11json += ",\"Inputs\":" + AV10inputs.ToJSonString(false) + ",\"Recipients\":" + AV12recipients.ToJSonString(false) + ",\"ExtraInputs\":" + AV9extraInputs.ToJSonString(false) + ",\"ChangeOutputs\":" + AV8changeOutputs.ToJSonString(false) + "}";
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
         AV11json = "";
         /* GeneXus formulas. */
      }

      private string AV11json ;
      private GeneXus.Programs.wallet.SdtWalletSpendRequest AV13request ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV10inputs ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtWalletSpendRecipient> AV12recipients ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtRubyInput> AV9extraInputs ;
      private GxSimpleCollection<long> AV8changeOutputs ;
      private string aP5_json ;
   }

}
