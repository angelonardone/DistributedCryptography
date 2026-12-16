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
   public class gethsmsettings : GXProcedure
   {
      public gethsmsettings( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public gethsmsettings( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( out bool aP0_isActive ,
                           out bool aP1_requireHmac ,
                           out bool aP2_hasApiKey ,
                           out int aP3_generation ,
                           out string aP4_decryptOnlyGenerations ,
                           out int aP5_runningGeneration ,
                           out bool aP6_findPending ,
                           out string aP7_findResult ,
                           out string aP8_error ,
                           out bool aP9_onRuby )
      {
         this.AV11isActive = false ;
         this.AV12requireHmac = false ;
         this.AV9hasApiKey = false ;
         this.AV16generation = 0 ;
         this.AV13decryptOnlyGenerations = "" ;
         this.AV18runningGeneration = 0 ;
         this.AV14findPending = false ;
         this.AV15findResult = "" ;
         this.AV8error = "" ;
         this.AV22onRuby = false ;
         initialize();
         ExecuteImpl();
         aP0_isActive=this.AV11isActive;
         aP1_requireHmac=this.AV12requireHmac;
         aP2_hasApiKey=this.AV9hasApiKey;
         aP3_generation=this.AV16generation;
         aP4_decryptOnlyGenerations=this.AV13decryptOnlyGenerations;
         aP5_runningGeneration=this.AV18runningGeneration;
         aP6_findPending=this.AV14findPending;
         aP7_findResult=this.AV15findResult;
         aP8_error=this.AV8error;
         aP9_onRuby=this.AV22onRuby;
      }

      public bool executeUdp( out bool aP0_isActive ,
                              out bool aP1_requireHmac ,
                              out bool aP2_hasApiKey ,
                              out int aP3_generation ,
                              out string aP4_decryptOnlyGenerations ,
                              out int aP5_runningGeneration ,
                              out bool aP6_findPending ,
                              out string aP7_findResult ,
                              out string aP8_error )
      {
         execute(out aP0_isActive, out aP1_requireHmac, out aP2_hasApiKey, out aP3_generation, out aP4_decryptOnlyGenerations, out aP5_runningGeneration, out aP6_findPending, out aP7_findResult, out aP8_error, out aP9_onRuby);
         return AV22onRuby ;
      }

      public void executeSubmit( out bool aP0_isActive ,
                                 out bool aP1_requireHmac ,
                                 out bool aP2_hasApiKey ,
                                 out int aP3_generation ,
                                 out string aP4_decryptOnlyGenerations ,
                                 out int aP5_runningGeneration ,
                                 out bool aP6_findPending ,
                                 out string aP7_findResult ,
                                 out string aP8_error ,
                                 out bool aP9_onRuby )
      {
         this.AV11isActive = false ;
         this.AV12requireHmac = false ;
         this.AV9hasApiKey = false ;
         this.AV16generation = 0 ;
         this.AV13decryptOnlyGenerations = "" ;
         this.AV18runningGeneration = 0 ;
         this.AV14findPending = false ;
         this.AV15findResult = "" ;
         this.AV8error = "" ;
         this.AV22onRuby = false ;
         SubmitImpl();
         aP0_isActive=this.AV11isActive;
         aP1_requireHmac=this.AV12requireHmac;
         aP2_hasApiKey=this.AV9hasApiKey;
         aP3_generation=this.AV16generation;
         aP4_decryptOnlyGenerations=this.AV13decryptOnlyGenerations;
         aP5_runningGeneration=this.AV18runningGeneration;
         aP6_findPending=this.AV14findPending;
         aP7_findResult=this.AV15findResult;
         aP8_error=this.AV8error;
         aP9_onRuby=this.AV22onRuby;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV8error), null);
         AV11isActive = AV10HSMconfigSDT.gxTpr_Isactive;
         AV12requireHmac = AV10HSMconfigSDT.gxTpr_Requirehmac;
         AV9hasApiKey = (bool)(!String.IsNullOrEmpty(StringUtil.RTrim( AV10HSMconfigSDT.gxTpr_Apikey)));
         AV16generation = AV10HSMconfigSDT.gxTpr_Generation;
         if ( AV16generation < 1 )
         {
            AV16generation = 1;
         }
         AV13decryptOnlyGenerations = AV10HSMconfigSDT.gxTpr_Decryptonlygenerations;
         AV18runningGeneration = 0;
         if ( AV17HsmManager.isrunningwithapikey(AV10HSMconfigSDT.gxTpr_Apikey) )
         {
            AV18runningGeneration = AV17HsmManager.getcurrentgeneration();
         }
         AV14findPending = (bool)(!String.IsNullOrEmpty(StringUtil.RTrim( AV10HSMconfigSDT.gxTpr_Findpubkey)));
         AV15findResult = AV10HSMconfigSDT.gxTpr_Findresult;
         AV22onRuby = AV10HSMconfigSDT.gxTpr_Onruby;
         if ( AV22onRuby && AV11isActive )
         {
            GXt_SdtWallet1 = AV19wallet;
            new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
            AV19wallet = GXt_SdtWallet1;
            AV23walletTypeText = AV19wallet.gxTpr_Wallettype;
            AV21rubyResult.FromJSonString(AV20rubyProcessor.hsmgenerations(StringUtil.Trim( AV19wallet.gxTpr_Rubydevice), 7000, AV23walletTypeText), null);
            if ( AV21rubyResult.gxTpr_Success )
            {
               AV16generation = AV21rubyResult.gxTpr_Current;
               AV13decryptOnlyGenerations = AV21rubyResult.gxTpr_Decryptonly;
            }
            else
            {
               AV8error = "Ruby: " + StringUtil.Trim( AV21rubyResult.gxTpr_Error);
            }
            AV18runningGeneration = 0;
            if ( AV17HsmManager.isonruby() && AV17HsmManager.isrunningwithapikey(AV10HSMconfigSDT.gxTpr_Apikey) )
            {
               AV18runningGeneration = AV17HsmManager.getcurrentgeneration();
            }
         }
         AV10HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV13decryptOnlyGenerations = "";
         AV15findResult = "";
         AV8error = "";
         AV10HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV17HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         AV19wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV23walletTypeText = "";
         AV21rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV20rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         /* GeneXus formulas. */
      }

      private int AV16generation ;
      private int AV18runningGeneration ;
      private string AV13decryptOnlyGenerations ;
      private string AV15findResult ;
      private string AV8error ;
      private bool AV11isActive ;
      private bool AV12requireHmac ;
      private bool AV9hasApiKey ;
      private bool AV14findPending ;
      private bool AV22onRuby ;
      private string AV23walletTypeText ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV10HSMconfigSDT ;
      private GeneXus.Programs.hsm.SdtHsmManager AV17HsmManager ;
      private GeneXus.Programs.wallet.SdtWallet AV19wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtRubyResult AV21rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV20rubyProcessor ;
      private bool aP0_isActive ;
      private bool aP1_requireHmac ;
      private bool aP2_hasApiKey ;
      private int aP3_generation ;
      private string aP4_decryptOnlyGenerations ;
      private int aP5_runningGeneration ;
      private bool aP6_findPending ;
      private string aP7_findResult ;
      private string aP8_error ;
      private bool aP9_onRuby ;
   }

}
