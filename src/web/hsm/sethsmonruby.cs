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
namespace GeneXus.Programs.hsm {
   public class sethsmonruby : GXProcedure
   {
      public sethsmonruby( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public sethsmonruby( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( bool aP0_onRuby ,
                           out string aP1_error )
      {
         this.AV12onRuby = aP0_onRuby;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP1_error=this.AV8error;
      }

      public string executeUdp( bool aP0_onRuby )
      {
         execute(aP0_onRuby, out aP1_error);
         return AV8error ;
      }

      public void executeSubmit( bool aP0_onRuby ,
                                 out string aP1_error )
      {
         this.AV12onRuby = aP0_onRuby;
         this.AV8error = "" ;
         SubmitImpl();
         aP1_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV8error = "";
         GXt_SdtWallet1 = AV13wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV13wallet = GXt_SdtWallet1;
         if ( StringUtil.StrCmp(AV13wallet.gxTpr_Keystorage, "Ruby") != 0 )
         {
            AV8error = "Only a Ruby wallet can keep its HSM on Ruby";
            cleanup();
            if (true) return;
         }
         AV9HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV8error), null);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            if ( ! AV9HSMconfigSDT.gxTpr_Isactive )
            {
               AV8error = "Activate the HSM first";
            }
            else
            {
               AV11isMine = AV10HsmManager.isrunningwithapikey(AV9HSMconfigSDT.gxTpr_Apikey);
               AV9HSMconfigSDT.gxTpr_Onruby = AV12onRuby;
               GXt_char2 = AV8error;
               new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "hsm.dat",  AV9HSMconfigSDT.ToJSonString(false, true), out  GXt_char2) ;
               AV8error = GXt_char2;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) && AV11isMine )
               {
                  AV10HsmManager.clear();
               }
            }
         }
         AV9HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV8error = "";
         AV13wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV9HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV10HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private string AV8error ;
      private string GXt_char2 ;
      private bool AV12onRuby ;
      private bool AV11isMine ;
      private GeneXus.Programs.wallet.SdtWallet AV13wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV9HSMconfigSDT ;
      private GeneXus.Programs.hsm.SdtHsmManager AV10HsmManager ;
      private string aP1_error ;
   }

}
