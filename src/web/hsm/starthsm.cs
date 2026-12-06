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
   public class starthsm : GXProcedure
   {
      public starthsm( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public starthsm( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_hsmRootExtPrivKey ,
                           string aP1_networkType ,
                           out string aP2_error )
      {
         this.AV12hsmRootExtPrivKey = aP0_hsmRootExtPrivKey;
         this.AV16networkType = aP1_networkType;
         this.AV9error = "" ;
         initialize();
         ExecuteImpl();
         aP2_error=this.AV9error;
      }

      public string executeUdp( string aP0_hsmRootExtPrivKey ,
                                string aP1_networkType )
      {
         execute(aP0_hsmRootExtPrivKey, aP1_networkType, out aP2_error);
         return AV9error ;
      }

      public void executeSubmit( string aP0_hsmRootExtPrivKey ,
                                 string aP1_networkType ,
                                 out string aP2_error )
      {
         this.AV12hsmRootExtPrivKey = aP0_hsmRootExtPrivKey;
         this.AV16networkType = aP1_networkType;
         this.AV9error = "" ;
         SubmitImpl();
         aP2_error=this.AV9error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV9error = "";
         AV13HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV17readError), null);
         if ( AV13HSMconfigSDT.gxTpr_Isactive && AV13HSMconfigSDT.gxTpr_Onruby )
         {
            if ( AV14HsmManager.isrunningwithapikey(AV13HSMconfigSDT.gxTpr_Apikey) && ! AV14HsmManager.isonruby() )
            {
               AV14HsmManager.clear();
            }
         }
         if ( AV13HSMconfigSDT.gxTpr_Isactive && ! AV13HSMconfigSDT.gxTpr_Onruby )
         {
            AV8changed = false;
            if ( AV13HSMconfigSDT.gxTpr_Generation < 1 )
            {
               AV13HSMconfigSDT.gxTpr_Generation = 1;
               AV8changed = true;
            }
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13HSMconfigSDT.gxTpr_Findpubkey)) )
            {
               AV11found = AV14HsmManager.findgeneration(AV12hsmRootExtPrivKey, AV16networkType, AV13HSMconfigSDT.gxTpr_Findindex, AV13HSMconfigSDT.gxTpr_Findpubkey, 1000);
               if ( AV11found > 0 )
               {
                  AV13HSMconfigSDT.gxTpr_Generation = AV11found;
                  AV13HSMconfigSDT.gxTpr_Decryptonlygenerations = "";
                  AV13HSMconfigSDT.gxTpr_Findresult = "Generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV11found), 10, 0))+" found: the HSM uses it.";
               }
               else
               {
                  AV10findError = AV14HsmManager.getlasterror();
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10findError)) )
                  {
                     AV13HSMconfigSDT.gxTpr_Findresult = "No generation from 1 to 1000 has that public key at index "+StringUtil.Trim( StringUtil.Str( (decimal)(AV13HSMconfigSDT.gxTpr_Findindex), 10, 0))+". The HSM keeps generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV13HSMconfigSDT.gxTpr_Generation), 10, 0))+".";
                  }
                  else
                  {
                     AV13HSMconfigSDT.gxTpr_Findresult = "Find my generation failed: "+StringUtil.Trim( AV10findError);
                  }
               }
               AV13HSMconfigSDT.gxTpr_Findpubkey = "";
               AV13HSMconfigSDT.gxTpr_Findindex = 0;
               AV8changed = true;
            }
            if ( AV8changed )
            {
               GXt_char1 = AV9error;
               new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "hsm.dat",  AV13HSMconfigSDT.ToJSonString(false, true), out  GXt_char1) ;
               AV9error = GXt_char1;
            }
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9error)) )
            {
               AV14HsmManager.clear();
               AV15initOk = AV14HsmManager.initialize(AV12hsmRootExtPrivKey, AV16networkType, AV13HSMconfigSDT.gxTpr_Generation, AV13HSMconfigSDT.gxTpr_Decryptonlygenerations, AV13HSMconfigSDT.gxTpr_Apikey, AV13HSMconfigSDT.gxTpr_Requirehmac);
               if ( ! AV15initOk )
               {
                  AV9error = "There is a problem initializing the HSM module: " + AV14HsmManager.getlasterror();
               }
            }
         }
         AV13HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV9error = "";
         AV13HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV17readError = "";
         AV14HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         AV10findError = "";
         GXt_char1 = "";
         /* GeneXus formulas. */
      }

      private int AV11found ;
      private string AV12hsmRootExtPrivKey ;
      private string AV16networkType ;
      private string AV9error ;
      private string AV17readError ;
      private string AV10findError ;
      private string GXt_char1 ;
      private bool AV8changed ;
      private bool AV15initOk ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV13HSMconfigSDT ;
      private GeneXus.Programs.hsm.SdtHsmManager AV14HsmManager ;
      private string aP2_error ;
   }

}
