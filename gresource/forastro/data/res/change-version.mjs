import {test} from 'node:test'
import {exec, spawn} from 'node:child_process'
import fs from 'node:fs/promises'
import path from 'node:path'

let extension_api_dir = path.join(import.meta.dirname, `/godot_mono_extension_api/json`)
let gen_output_dir = path.join(import.meta.dirname, `/godot_mono_extension_api`)

test('gen extension api', async () => {
	const sub = spawn('godot-mono', ['--dump-extension-api', '--headless'], {cwd: import.meta.dirname})
	sub.stdout.pipe(process.stdout)
	sub.stderr.pipe(process.stderr)
})

test('change version ', async () => {
	let file = await fs.readFile(path.join(import.meta.dirname, './extension_api.json'))
	let json = JSON.parse(file)
	let keys = Object.keys(json)

	try {
		await fs.mkdir(extension_api_dir, {recursive: true})
	} catch (e) {
		if (e instanceof Error && e.code != 'EEXIST') {
			throw e
		}
	}
	for (let key of keys) {
		await fs.writeFile(path.join(extension_api_dir, key + '.json'), JSON.stringify(json[key], null, '\t'), (err) => {
			if (err) {
				debugger
				throw err
			}
		})
	}
})

test('remove extension api', async () => {
	await fs.rm(path.join(import.meta.dirname, './extension_api.json'))
})
