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
namespace GeneXus.Programs.wallet.registered {
   public class checkmultisiggroupkeys : GXProcedure
   {
      public checkmultisiggroupkeys( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public checkmultisiggroupkeys( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                           bool aP1_checkOtherGroups ,
                           out string aP2_error )
      {
         this.AV14group_sdt = aP0_group_sdt;
         this.AV12checkOtherGroups = aP1_checkOtherGroups;
         this.AV13error = "" ;
         initialize();
         ExecuteImpl();
         aP2_error=this.AV13error;
      }

      public string executeUdp( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                                bool aP1_checkOtherGroups )
      {
         execute(aP0_group_sdt, aP1_checkOtherGroups, out aP2_error);
         return AV13error ;
      }

      public void executeSubmit( GeneXus.Programs.wallet.registered.SdtGroup_SDT aP0_group_sdt ,
                                 bool aP1_checkOtherGroups ,
                                 out string aP2_error )
      {
         this.AV14group_sdt = aP0_group_sdt;
         this.AV12checkOtherGroups = aP1_checkOtherGroups;
         this.AV13error = "" ;
         SubmitImpl();
         aP2_error=this.AV13error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV13error = "";
         AV19names.Clear();
         AV16keys.Clear();
         AV23ownerKey = "";
         if ( ! ( ( AV14group_sdt.gxTpr_Grouptype == 50 ) || ( ( AV14group_sdt.gxTpr_Grouptype == 30 ) || ( AV14group_sdt.gxTpr_Grouptype == 35 ) ) || ( AV14group_sdt.gxTpr_Grouptype == 60 ) || ( AV14group_sdt.gxTpr_Grouptype == 80 ) || ( AV14group_sdt.gxTpr_Grouptype == 90 ) ) )
         {
            cleanup();
            if (true) return;
         }
         AV22ownerDistinct = (bool)((((AV14group_sdt.gxTpr_Grouptype==30)||(AV14group_sdt.gxTpr_Grouptype==35))||(AV14group_sdt.gxTpr_Grouptype==80)));
         AV24ownerListed = false;
         AV26GXV1 = 1;
         while ( AV26GXV1 <= AV14group_sdt.gxTpr_Contact.Count )
         {
            AV15groupContact = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem)AV14group_sdt.gxTpr_Contact.Item(AV26GXV1));
            if ( AV15groupContact.gxTpr_Contactid == AV15groupContact.gxTpr_Contactgroupid )
            {
               AV24ownerListed = true;
            }
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV15groupContact.gxTpr_Extpubkeymultisigreceiving))) )
            {
               GXt_char1 = AV18name;
               new GeneXus.Programs.wallet.registered.getmemberdisplayname(context ).execute(  StringUtil.Trim( AV15groupContact.gxTpr_Contactusername), out  GXt_char1) ;
               AV18name = GXt_char1;
               if ( StringUtil.StrCmp(StringUtil.Trim( AV18name), "me") == 0 )
               {
                  AV18name = "this wallet";
               }
               AV19names.Add(StringUtil.Trim( AV18name), 0);
               AV16keys.Add(StringUtil.Trim( AV15groupContact.gxTpr_Extpubkeymultisigreceiving), 0);
            }
            AV26GXV1 = (int)(AV26GXV1+1);
         }
         if ( AV14group_sdt.gxTpr_Amigroupowner && ! AV24ownerListed && ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV14group_sdt.gxTpr_Extpubkeymultisigreceiving))) )
         {
            AV19names.Add("this wallet", 0);
            AV16keys.Add(StringUtil.Trim( AV14group_sdt.gxTpr_Extpubkeymultisigreceiving), 0);
            AV23ownerKey = StringUtil.Trim( AV14group_sdt.gxTpr_Extpubkeymultisigreceiving);
         }
         else
         {
            AV23ownerKey = StringUtil.Trim( AV14group_sdt.gxTpr_Othergroup.gxTpr_Extpubkeymultisigreceiving);
         }
         AV8i = 1;
         while ( AV8i <= AV16keys.Count )
         {
            AV9j = (short)(AV8i+1);
            while ( AV9j <= AV16keys.Count )
            {
               if ( StringUtil.StrCmp(((string)AV16keys.Item(AV8i)), ((string)AV16keys.Item(AV9j))) == 0 )
               {
                  AV13error = StringUtil.Trim( ((string)AV19names.Item(AV8i))) + " and " + StringUtil.Trim( ((string)AV19names.Item(AV9j))) + " are wallets of the same device (or of the same words): one device can not sign twice in a group. Delete this group in Smart Groups and create it again with only one of them";
                  cleanup();
                  if (true) return;
               }
               AV9j = (short)(AV9j+1);
            }
            AV8i = (short)(AV8i+1);
         }
         if ( AV12checkOtherGroups )
         {
            AV10all_groups_sdt.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "gropus.enc", out  AV11auxError), null);
            AV27GXV2 = 1;
            while ( AV27GXV2 <= AV10all_groups_sdt.Count )
            {
               AV17localGroup = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT)AV10all_groups_sdt.Item(AV27GXV2));
               if ( ( AV17localGroup.gxTpr_Groupid != AV14group_sdt.gxTpr_Groupid ) && ( AV17localGroup.gxTpr_Grouptype == AV14group_sdt.gxTpr_Grouptype ) && AV17localGroup.gxTpr_Isactive && ( AV17localGroup.gxTpr_Minimumshares == AV14group_sdt.gxTpr_Minimumshares ) )
               {
                  AV21otherKeys.Clear();
                  AV28GXV3 = 1;
                  while ( AV28GXV3 <= AV17localGroup.gxTpr_Contact.Count )
                  {
                     AV15groupContact = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem)AV17localGroup.gxTpr_Contact.Item(AV28GXV3));
                     if ( ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV15groupContact.gxTpr_Extpubkeymultisigreceiving))) )
                     {
                        AV21otherKeys.Add(StringUtil.Trim( AV15groupContact.gxTpr_Extpubkeymultisigreceiving), 0);
                     }
                     AV28GXV3 = (int)(AV28GXV3+1);
                  }
                  if ( AV21otherKeys.Count == AV16keys.Count )
                  {
                     AV25same = true;
                     AV29GXV4 = 1;
                     while ( AV29GXV4 <= AV16keys.Count )
                     {
                        AV20oneKey = ((string)AV16keys.Item(AV29GXV4));
                        if ( AV21otherKeys.IndexOf(StringUtil.Trim( AV20oneKey)) == 0 )
                        {
                           AV25same = false;
                           if (true) break;
                        }
                        AV29GXV4 = (int)(AV29GXV4+1);
                     }
                     if ( AV25same && AV22ownerDistinct )
                     {
                        AV25same = (bool)(((StringUtil.StrCmp(StringUtil.Trim( AV17localGroup.gxTpr_Othergroup.gxTpr_Extpubkeymultisigreceiving), StringUtil.Trim( AV23ownerKey))==0)));
                     }
                     if ( AV25same )
                     {
                        AV13error = "This group would have the same addresses as your group " + StringUtil.Trim( AV17localGroup.gxTpr_Groupname) + " (the same keys and the same minimum): it would be the same wallet. Delete it in Smart Groups and create it with other members or another minimum";
                        cleanup();
                        if (true) return;
                     }
                  }
               }
               AV27GXV2 = (int)(AV27GXV2+1);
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
         AV13error = "";
         AV19names = new GxSimpleCollection<string>();
         AV16keys = new GxSimpleCollection<string>();
         AV23ownerKey = "";
         AV15groupContact = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem(context);
         AV18name = "";
         GXt_char1 = "";
         AV10all_groups_sdt = new GXBaseCollection<GeneXus.Programs.wallet.registered.SdtGroup_SDT>( context, "Group_SDT", "distributedcryptography");
         AV11auxError = "";
         AV17localGroup = new GeneXus.Programs.wallet.registered.SdtGroup_SDT(context);
         AV21otherKeys = new GxSimpleCollection<string>();
         AV20oneKey = "";
         /* GeneXus formulas. */
      }

      private short AV8i ;
      private short AV9j ;
      private int AV26GXV1 ;
      private int AV27GXV2 ;
      private int AV28GXV3 ;
      private int AV29GXV4 ;
      private string AV13error ;
      private string GXt_char1 ;
      private string AV11auxError ;
      private bool AV12checkOtherGroups ;
      private bool AV22ownerDistinct ;
      private bool AV24ownerListed ;
      private bool AV25same ;
      private string AV23ownerKey ;
      private string AV18name ;
      private string AV20oneKey ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV14group_sdt ;
      private GxSimpleCollection<string> AV19names ;
      private GxSimpleCollection<string> AV16keys ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem AV15groupContact ;
      private GXBaseCollection<GeneXus.Programs.wallet.registered.SdtGroup_SDT> AV10all_groups_sdt ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV17localGroup ;
      private GxSimpleCollection<string> AV21otherKeys ;
      private string aP2_error ;
   }

}
