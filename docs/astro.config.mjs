// @ts-check
import { defineConfig } from 'astro/config';
import starlight from '@astrojs/starlight';
import starlightLinksValidator from 'starlight-links-validator';
import starlightImageZoom from 'starlight-image-zoom';

// Pages that describe features which are not in the public download yet.
// Remove the badge from a page when the release that contains the feature is published.
const nextRelease = { text: 'Next release', variant: 'tip' };

// https://astro.build/config
export default defineConfig({
	site: 'https://distributedcryptography.com',
	// the MuSig2 page of 0.925 became the two Advanced pages (2026-11-02)
	// the Legacy Multi Signature Wallet became the native SegWit Multi Signature Wallet (next release, 2026-12-09)
	redirects: {
		'/groups/musig2/': '/groups/advanced-delegated-multisignature/',
		'/groups/legacy-multisignature/': '/groups/multisig/',
	},
	integrations: [
		starlight({
			title: 'Distributed Cryptography',
			description:
				'User documentation of the Distributed Cryptography digital vault and Bitcoin wallet for desktops and servers.',
			logo: { src: './src/assets/logo.svg', alt: '' },
			favicon: '/favicon.svg',
			customCss: ['./src/styles/custom.css'],
			// The build fails if a page links to a page or heading that does not exist.
			// Screenshots open full size when clicked.
			plugins: [starlightLinksValidator(), starlightImageZoom()],
			lastUpdated: true,
			// English only for now. To add Spanish: add `es: { label: 'Español' }` here and
			// put the translated pages in src/content/docs/es/ (same file names).
			defaultLocale: 'root',
			locales: { root: { label: 'English', lang: 'en' } },
			social: [
				{
					icon: 'github',
					label: 'GitHub',
					href: 'https://github.com/angelonardone/DistributedCryptography',
				},
			],
			editLink: {
				baseUrl: 'https://github.com/angelonardone/DistributedCryptography/edit/main/docs/',
			},
			sidebar: [
				{
					label: 'Start here',
					items: [
						{ label: 'What is Distributed Cryptography?', slug: 'introduction' },
						{ label: 'FAQ', slug: 'faq' },
						{ label: 'Videos', slug: 'videos' },
					],
				},
				{
					label: 'Install',
					items: [
						{ label: 'Choose how to install', slug: 'install' },
						{ label: 'Docker', slug: 'install/docker' },
						{ label: 'Windows', slug: 'install/windows' },
						{ label: 'Mac', slug: 'install/mac' },
						{ label: 'Linux', slug: 'install/linux' },
						{ label: 'IIS (web app)', slug: 'install/iis' },
						{ label: 'Linux server (web app)', slug: 'install/linux-server' },
						{ label: 'Build from source', slug: 'install/build-from-source' },
					],
				},
				{
					label: 'Your wallet',
					items: [
						{ label: 'Create a wallet', slug: 'wallet/create' },
						{ label: 'Restore a wallet', slug: 'wallet/restore' },
						{ label: 'Increase the fee or cancel', slug: 'wallet/fees' },
						{ label: 'Advance Brain Wallet', slug: 'wallet/advance-brain-wallet' },
						{ label: 'Choose your servers', slug: 'wallet/servers' },
					],
				},
				{
					// 2026-11-27: Ruby, Trezor and Jade together (the Ruby pages keep their wallet/ addresses)
					label: 'Hardware keys',
					items: [
						{ label: 'Why a hardware key, and which one', slug: 'hardware-keys' },
						{ label: 'Ruby hardware key', slug: 'wallet/ruby' },
						{ label: 'Create a wallet with Ruby', slug: 'wallet/ruby-create' },
						{ label: 'Restore a Ruby wallet', slug: 'wallet/ruby-restore' },
						{ label: 'Replace a lost or broken Ruby', slug: 'wallet/ruby-replace' },
						{ label: 'Hot wallets from Ruby', slug: 'wallet/ruby-hot-wallets' },
						{ label: "Ruby's menus", slug: 'wallet/ruby-menus' },
						{ label: 'Trezor', slug: 'hardware-keys/trezor' },
						{ label: 'Jade', slug: 'hardware-keys/jade' },
					],
				},
				{
					label: 'Online features',
					items: [
						{ label: 'Anonymous login', slug: 'online' },
						{ label: 'Contacts', slug: 'online/contacts' },
						{ label: 'Chat', slug: 'online/chat' },
						{ label: 'Notifications', slug: 'online/notifications' },
						{ label: 'Send encrypted files', slug: 'online/send-files' },
					],
				},
				{
					label: 'Smart Groups',
					items: [
						{ label: 'What is a Smart Group?', slug: 'groups' },
						{ label: 'Why SegWit, and why Taproot is deprecated', slug: 'groups/why-segwit', badge: nextRelease },
						{ label: 'Consensus Backup', slug: 'groups/consensus-backup' },
						{ label: 'Multi Signature Wallet', slug: 'groups/multisig', badge: nextRelease },
						{ label: 'Delegated Multi Signature Wallet', slug: 'groups/delegated', badge: nextRelease },
						{ label: 'Time-Encrypted Vault', slug: 'groups/vault', badge: nextRelease },
						{ label: 'How large can a group be?', slug: 'groups/group-sizes' },
						{ label: 'Shared passwords', slug: 'groups/shared-passwords' },
						{ label: 'Group Chat', slug: 'groups/group-chat' },
					],
				},
				{
					label: 'Deprecated (Taproot)',
					collapsed: true,
					items: [
						{ label: 'Delegated Multi Signature Wallet (Taproot)', slug: 'groups/delegated-multisignature' },
						{ label: 'Advanced Delegated Multi Signature Wallet', slug: 'groups/advanced-delegated-multisignature' },
						{ label: 'Multi Signature Wallet (Taproot)', slug: 'groups/multi-signature' },
						{ label: 'Advanced Multi Signature Wallet', slug: 'groups/advanced-multi-signature' },
						{ label: 'Time-Encrypted Vault (Taproot)', slug: 'groups/time-encrypted-vault' },
					],
				},
				{
					label: 'Offline tools',
					items: [
						{ label: 'Overview', slug: 'offline' },
						{ label: 'Encrypted notes', slug: 'offline/notes' },
						{ label: 'Encrypted files', slug: 'offline/encrypted-files' },
						{ label: 'Encrypted passwords', slug: 'offline/passwords' },
						{ label: 'Authenticators', slug: 'offline/authenticators' },
						{ label: 'Create QR codes', slug: 'offline/qr-codes' },
						{ label: 'Split a secret', slug: 'offline/split-a-secret' },
						{ label: 'HSM', slug: 'offline/hsm' },
						{ label: 'The HSM on Ruby', slug: 'offline/hsm-ruby' },
					],
				},
				{
					label: 'Security and privacy',
					items: [
						{ label: 'How your data is protected', slug: 'security' },
						{ label: 'What our servers can see', slug: 'security/privacy' },
						{ label: 'Bitcoin standards', slug: 'security/standards' },
					],
				},
				{
					label: 'Guides',
					items: [{ label: 'Bitcoin multisignature: a practical guide', slug: 'guides/multisig' }],
				},
				{
					label: 'Reference',
					items: [
						{ label: 'The Bitcoin BLAKE2b fork (BTCB2)', slug: 'reference/bitcoin-blake2b-fork' },
						{ label: 'BIP-110 and multisignature groups', slug: 'reference/bip110-multisignature' },
						{ label: 'License and patents', slug: 'reference/license' },
					],
				},
			],
		}),
	],
});
